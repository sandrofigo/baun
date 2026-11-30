using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualStudio.SolutionPersistence;
using Microsoft.VisualStudio.SolutionPersistence.Model;
using Microsoft.VisualStudio.SolutionPersistence.Serializer;
using Spectre.Console;
using Spectre.Console.Cli;

namespace Baun.Cli;

/// <summary>
/// The kind of build <c>baun init</c> creates.
/// </summary>
internal enum BuildKind
{
    /// <summary>A single <c>Build.cs</c> file in the current folder.</summary>
    SingleFile,

    /// <summary>A build project in a <c>build</c> subfolder.</summary>
    Project,
}

/// <summary>
/// Implements <c>baun init</c>, which creates a new build, and by default bootstrap scripts that run it on machines
/// without the .NET SDK.
/// </summary>
internal sealed class InitCommand(IAnsiConsole console, CliContext context) : AsyncCommand<InitCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("--single-file")]
        [Description("Create a single Build.cs file in the current folder.")]
        public bool SingleFile { get; init; }

        [CommandOption("--project")]
        [Description("Create a build project in a 'build' subfolder.")]
        public bool Project { get; init; }

        [CommandOption("--no-bootstrap")]
        [Description("Don't create the build.sh, build.ps1 and build.cmd scripts that install the .NET SDK when it's missing.")]
        public bool NoBootstrap { get; init; }

        public override ValidationResult Validate() =>
            SingleFile && Project
                ? ValidationResult.Error("Use either --single-file or --project, not both.")
                : ValidationResult.Success();
    }

    public override Task<int> ExecuteAsync(CommandContext commandContext, Settings settings, CancellationToken cancellationToken) =>
        context.Build is { } build
            ? UpdateBootstrapScriptsAsync(build, settings, cancellationToken)
            : CreateBuildAsync(settings, cancellationToken);

    /// <summary>
    /// Writes the bootstrap scripts of an existing build, and the IDE settings of a project build, overwriting
    /// existing ones, and creates <c>.baun/parameters.json</c> if it's missing. The build itself is left alone.
    /// </summary>
    private async Task<int> UpdateBootstrapScriptsAsync(BuildLocation build, Settings settings, CancellationToken cancellationToken)
    {
        string buildPath = Relative(build.ProjectFile ?? build.BuildFile);

        if (settings.SingleFile || settings.Project || settings.NoBootstrap)
        {
            console.WriteError(Markup.Escape($"A build already exists ({buildPath}). In an existing build, baun init only updates the bootstrap scripts, so it doesn't take --single-file, --project or --no-bootstrap."));
            return 1;
        }

        // The scripts run Build.cs or build/_build.csproj next to them.
        bool scriptsFindBuild = build.ProjectFile is null
            ? build.BuildFile == context.Directory / BuildLocator.BuildFileName
            : build.ProjectFile == BuildFolder / BuildLocator.ProjectFileName;

        if (!scriptsFindBuild)
        {
            console.WriteError(Markup.Escape($"The bootstrap scripts run a single-file Build.cs or build/_build.csproj in the folder they're in, but the build is {buildPath}."));
            return 1;
        }

        if (build.ProjectFile is not null)
        {
            await WriteIdeSettingsAsync(cancellationToken);
        }

        await WriteBootstrapScriptsAsync(cancellationToken);
        await CreateParametersFileAsync(bootstrap: true, cancellationToken);
        await MarkExecutableAsync([context.Directory / BootstrapScripts.ShellScriptName]);

        return 0;
    }

    /// <summary>
    /// Creates an empty <c>.baun/parameters.json</c> unless it already exists: in the nearest <c>.baun</c> folder of the
    /// current folder or its parents, where the build reads it, or in a new <c>.baun</c> folder in the current folder.
    /// It holds the user's parameter values, so it's never overwritten. Also ignores the temp folder of baun in
    /// <c>.baun/.gitignore</c>, and with <paramref name="bootstrap"/> the SDK folder of the bootstrap scripts, which
    /// install it into the same <c>.baun</c> folder.
    /// </summary>
    private async Task CreateParametersFileAsync(bool bootstrap, CancellationToken cancellationToken)
    {
        AbsolutePath root = RepositoryRoot.TryFind(context.Directory) ?? context.Directory;
        AbsolutePath folder = root / RepositoryRoot.FolderName;
        AbsolutePath path = folder / RepositoryRoot.ParametersFileName;

        Directory.CreateDirectory(folder);

        if (!File.Exists(path))
        {
            await WriteFileAsync(path, "{}\n", cancellationToken);
        }

        List<string> ignored = [RepositoryRoot.TempFolderName + "/"];

        if (bootstrap)
        {
            ignored.Add(BootstrapScripts.DotnetFolderName + "/");
        }

        await AddToGitIgnoreAsync(folder / ".gitignore", ignored, cancellationToken);
    }

    /// <summary>
    /// Writes the bootstrap scripts, overwriting existing ones.
    /// </summary>
    private async Task WriteBootstrapScriptsAsync(CancellationToken cancellationToken)
    {
        foreach ((AbsolutePath path, string content) in BootstrapScripts.Create(context.Directory))
        {
            await WriteFileAsync(path, content, cancellationToken);
        }
    }

    /// <summary>
    /// Creates a new build, <c>.baun/parameters.json</c> and by default its bootstrap scripts. Existing build files and
    /// parameters are never overwritten, but existing bootstrap scripts and the IDE settings of a project
    /// build are.
    /// </summary>
    private async Task<int> CreateBuildAsync(Settings settings, CancellationToken cancellationToken)
    {
        BuildKind kind = settings switch
        {
            { SingleFile: true } => BuildKind.SingleFile,
            { Project: true } => BuildKind.Project,
            _ when console.Profile.Capabilities.Interactive => AskForKind(),
            _ => BuildKind.Project
        };

        var files = kind == BuildKind.SingleFile
            ? CreateSingleFileBuild(context.Directory, context.BaunVersion)
            : CreateProjectBuild(context.Directory, context.BaunVersion);

        // Files that must be executable: the single-file build for its shebang, and the shell script.
        var executables = new List<AbsolutePath>();

        if (kind == BuildKind.SingleFile)
        {
            executables.Add(context.Directory / BuildLocator.BuildFileName);
        }

        AbsolutePath? existing = files.Keys.FirstOrDefault(path => File.Exists(path));

        if (existing is not null)
        {
            console.WriteError(Markup.Escape($"{Relative(existing)} already exists."));
            return 1;
        }

        foreach ((AbsolutePath path, string content) in files)
        {
            Directory.CreateDirectory(path.Parent!);
            await WriteFileAsync(path, content, cancellationToken);
        }

        if (kind == BuildKind.Project)
        {
            await CreateDirectoryBuildFilesAsync(cancellationToken);
            await WriteIdeSettingsAsync(cancellationToken);
            await AddToSolutionAsync(files.Keys.Single(path => path.Extension == ".csproj"), cancellationToken);
        }

        AbsolutePath gitIgnore = context.Directory / ".gitignore";

        // A repository without a .gitignore would commit the build output of the build project. An existing .gitignore
        // is left to its own rules for it, which may be spelled differently, such as [Bb]in/.
        if (kind == BuildKind.Project && !File.Exists(gitIgnore))
        {
            await AddToGitIgnoreAsync(gitIgnore, ["bin/", "obj/"], cancellationToken);
        }

        if (!settings.NoBootstrap)
        {
            await WriteBootstrapScriptsAsync(cancellationToken);
            executables.Add(context.Directory / BootstrapScripts.ShellScriptName);
        }

        await CreateParametersFileAsync(bootstrap: !settings.NoBootstrap, cancellationToken);
        await MarkExecutableAsync(executables);

        WriteNextSteps(bootstrap: !settings.NoBootstrap);

        return 0;
    }

    /// <summary>
    /// Writes how to run the new build.
    /// </summary>
    private void WriteNextSteps(bool bootstrap)
    {
        Grid grid = new Grid()
            .AddColumn(new GridColumn().PadLeft(2).PadRight(2))
            .AddColumn()
            .AddRow(Theme.Accent("baun"), Theme.Faint("Run the entry step"))
            .AddRow(Theme.Accent("baun Compile"), Theme.Faint("Run a specific step"));

        if (bootstrap)
        {
            grid.AddRow(Theme.Accent("./build.sh"), Theme.Faint("Run without the baun tool or the .NET SDK on Linux and macOS"));
            grid.AddRow(Theme.Accent("./build.cmd"), Theme.Faint("Run without the baun tool or the .NET SDK on Windows"));
        }

        console.WriteLine();
        console.MarkupLine("Next steps:");
        console.Write(grid);
    }

    /// <summary>
    /// Adds the <paramref name="entries"/> that are missing to the <c>.gitignore</c> at <paramref name="path"/>, creating
    /// the file if needed.
    /// </summary>
    private async Task AddToGitIgnoreAsync(AbsolutePath path, IReadOnlyList<string> entries, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            await WriteFileAsync(path, string.Concat(entries.Select(entry => entry + "\n")), cancellationToken);
            return;
        }

        string content;
        Encoding encoding;

        // Keeps the encoding of the existing file, such as a BOM, when it's rewritten.
        using (var reader = new StreamReader(path, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true))
        {
            content = await reader.ReadToEndAsync(cancellationToken);
            encoding = reader.CurrentEncoding;
        }

        var ignored = content
            .Split('\n')
            .Select(line => line.Trim().Trim('/'))
            .ToHashSet();
        var missing = entries.Where(entry => !ignored.Contains(entry.Trim('/'))).ToList();

        if (missing.Count == 0)
        {
            return;
        }

        string separator = content.Length == 0 || content.EndsWith('\n') ? string.Empty : "\n";
        await WriteFileAsync(path, content + separator + string.Concat(missing.Select(entry => entry + "\n")), encoding, cancellationToken);
    }

    /// <summary>
    /// Asks whether to add the new build project to a solution (<c>.sln</c> or <c>.slnx</c>) in the current folder or
    /// its subfolders, and
    /// adds it to the root of the solution with <c>dotnet sln add</c>, excluded from the solution's build. Doesn't ask,
    /// and doesn't add it, when there is no solution or baun init can't ask.
    /// </summary>
    private async Task AddToSolutionAsync(AbsolutePath projectFile, CancellationToken cancellationToken)
    {
        var solutions = FindSolutions(context.Directory, depth: 0)
            .Select(Relative)
            .OrderBy(path => path.Count(c => c == Path.DirectorySeparatorChar))
            .ThenBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (solutions.Count == 0 || !console.Profile.Capabilities.Interactive)
        {
            return;
        }

        string project = Relative(projectFile);
        string? solution = AskForSolution(solutions, project);

        if (solution is null)
        {
            return;
        }

        if (!await TryRunAsync("dotnet", ["sln", solution, "add", "--in-root", project]))
        {
            string command = $"dotnet sln {solution} add --in-root {project}";
            console.WriteWarning($"Couldn't add {Markup.Escape(project)} to {Markup.Escape(solution)}. Run {Theme.Accent(command)} to add it.");
            return;
        }

        if (await TryExcludeFromBuildAsync(context.Directory / solution, projectFile, cancellationToken))
        {
            console.WriteSuccess($"Added {Markup.Escape(project)} to {Markup.Escape(solution)}, excluded from its build");
        }
        else
        {
            console.WriteSuccess($"Added {Markup.Escape(project)} to {Markup.Escape(solution)}");
            console.WriteWarning($"Couldn't exclude {Markup.Escape(project)} from the build of {Markup.Escape(solution)}. Turn off building it in the solution's configurations, so building the solution doesn't overwrite the running build.");
        }
    }

    /// <summary>
    /// Turns off building <paramref name="projectFile"/> in all configurations of <paramref name="solution"/>. Building
    /// the solution from a step would otherwise rebuild the build project while it runs, which fails on Windows, where
    /// its files are locked.
    /// </summary>
    /// <returns><see langword="false"/> if the solution can't be read or written, or doesn't contain the project.</returns>
    private static async Task<bool> TryExcludeFromBuildAsync(AbsolutePath solution, AbsolutePath projectFile, CancellationToken cancellationToken)
    {
        try
        {
            ISolutionSerializer serializer = SolutionSerializers.GetSerializerByMoniker(solution)!;
            SolutionModel model = await serializer.OpenAsync(solution, cancellationToken);

            // Solutions separate the directories of project paths with \, also on Linux and macOS.
            SolutionProjectModel? project = model.SolutionProjects.FirstOrDefault(item =>
                (AbsolutePath)Path.GetFullPath(item.FilePath.Replace('\\', '/'), solution.Parent!) == projectFile);

            if (project is null)
            {
                return false;
            }

            project.AddProjectConfigurationRule(new ConfigurationRule(BuildDimension.Build, "*", "*", bool.FalseString));
            await serializer.SaveAsync(solution, model, cancellationToken);
            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Finds the solutions in <paramref name="directory"/> and up to <see cref="SolutionSearchDepth"/> levels of
    /// subfolders, skipping hidden folders and build output.
    /// </summary>
    private static IEnumerable<AbsolutePath> FindSolutions(AbsolutePath directory, int depth)
    {
        IEnumerable<AbsolutePath> solutions = Directory.EnumerateFiles(directory)
            .Select(path => (AbsolutePath)path)
            .Where(path => path.Extension.ToLowerInvariant() is ".sln" or ".slnx");

        if (depth == SolutionSearchDepth)
        {
            return solutions;
        }

        return solutions.Concat(Directory.EnumerateDirectories(directory)
            .Select(path => (AbsolutePath)path)
            .Where(path => !path.Name.StartsWith('.') && !_skippedFolders.Contains(path.Name))
            .SelectMany(path => FindSolutions(path, depth + 1)));
    }

    private const int SolutionSearchDepth = 3;

    private static readonly HashSet<string> _skippedFolders = new(StringComparer.OrdinalIgnoreCase) { "bin", "obj", "node_modules" };

    private string? AskForSolution(List<string> solutions, string project)
    {
        if (solutions.Count == 1)
        {
            var confirmation = new ConfirmationPrompt($"Add {Theme.Accent(project)} to {Theme.Accent(solutions[0])}?")
            {
                ChoicesStyle = Theme.PrimaryStyle,
                DefaultValueStyle = Theme.FaintStyle,
            };

            return console.Prompt(confirmation) ? solutions[0] : null;
        }

        const string none = "";

        string choice = Select(
            $"Add {project} to a solution?",
            [.. solutions, none],
            solution => solution == none ? "Don't add it" : solution);

        return choice == none ? null : choice;
    }

    /// <summary>
    /// Asks to pick one of <paramref name="choices"/>, then writes the question and the answer, since the prompt
    /// disappears once answered.
    /// </summary>
    /// <param name="title">The question.</param>
    /// <param name="choices">The choices.</param>
    /// <param name="label">Returns a choice's label.</param>
    /// <param name="hint">Returns a faint hint shown after a choice's label in the prompt, or <see langword="null"/>.</param>
    /// <param name="defaultValue">The default value to select.</param>
    private T Select<T>(string title, IEnumerable<T> choices, Func<T, string> label, Func<T, string?>? hint = null, T? defaultValue = default)
        where T : notnull
    {
        T choice = console.Prompt(
            new SelectionPrompt<T>()
                .Title(Markup.Escape(title))
                .HighlightStyle(Theme.PrimaryStyle)
                .AddChoices(choices)
                .DefaultValue(defaultValue)
                .UseConverter(item => Markup.Escape(label(item)) + (hint?.Invoke(item) is { } text ? " " + Theme.Faint(text) : "")));

        console.WriteSuccess($"{Markup.Escape(title)} {Theme.Faint(console.Chevron())} {Theme.Accent(label(choice))}");
        return choice;
    }

    /// <summary>
    /// Makes <paramref name="paths"/> executable on disk and, inside a git repository, in git's index, so they stay
    /// executable when committed from any operating system, including Windows.
    /// </summary>
    private async Task MarkExecutableAsync(IReadOnlyList<AbsolutePath> paths)
    {
        if (paths.Count == 0)
        {
            return;
        }

        if (!OperatingSystem.IsWindows())
        {
            foreach (AbsolutePath path in paths)
            {
                File.SetUnixFileMode(path, File.GetUnixFileMode(path) | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
            }
        }

        if (!IsInGitRepository(context.Directory))
        {
            return;
        }

        var relativePaths = paths.Select(Relative).ToList();
        bool staged = await TryRunAsync("git", ["add", "--chmod=+x", "--", .. relativePaths]);
        string list = string.Join(", ", relativePaths);

        if (staged)
        {
            console.WriteSuccess($"Staged {Markup.Escape(list)} as executable in git");
        }
        else
        {
            string command = $"git add --chmod=+x -- {string.Join(' ', relativePaths)}";
            console.WriteWarning($"Couldn't mark {Markup.Escape(list)} as executable in git. Run {Theme.Accent(command)} before committing.");
        }
    }

    /// <summary>
    /// Runs a process in the current folder.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the process exited with code 0; <see langword="false"/> if it failed or couldn't
    /// be started, for example because it isn't in the PATH.
    /// </returns>
    private async Task<bool> TryRunAsync(string fileName, IEnumerable<string> arguments)
    {
        var startInfo = new ProcessStartInfo(fileName) { WorkingDirectory = context.Directory };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            return await context.RunProcess(startInfo) == 0;
        }
        catch (Win32Exception)
        {
            return false;
        }
    }

    private static bool IsInGitRepository(AbsolutePath directory)
    {
        for (AbsolutePath? current = directory; current is not null; current = current.Parent)
        {
            AbsolutePath git = current / ".git";

            if (Directory.Exists(git) || File.Exists(git))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The folder of a project build in the current folder.
    /// </summary>
    private AbsolutePath BuildFolder => context.Directory / BuildLocator.BuildFolderName;

    private string Relative(AbsolutePath path) => Path.GetRelativePath(context.Directory, path);

    /// <summary>
    /// Writes a file as UTF-8 without a BOM, replacing an existing one, and reports it as created or updated.
    /// </summary>
    private Task WriteFileAsync(AbsolutePath path, string content, CancellationToken cancellationToken) =>
        WriteFileAsync(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), cancellationToken);

    /// <summary>
    /// Writes a file, replacing an existing one, and reports it as created or updated.
    /// </summary>
    private async Task WriteFileAsync(AbsolutePath path, string content, Encoding encoding, CancellationToken cancellationToken)
    {
        bool existed = File.Exists(path);
        await File.WriteAllTextAsync(path, content, encoding, cancellationToken);
        console.WriteSuccess($"{(existed ? "Updated" : "Created")} {Markup.Escape(Relative(path))}");
    }

    private BuildKind AskForKind() =>
        Select(
            "Which kind of build do you want to create?",
            [BuildKind.Project, BuildKind.SingleFile],
            kind => kind == BuildKind.SingleFile ? "Single file" : "Project",
            kind => kind == BuildKind.SingleFile ? "Build.cs in this folder" : "build/_build.csproj and build/Build.cs",
            BuildKind.Project);

    private static Dictionary<AbsolutePath, string> CreateSingleFileBuild(AbsolutePath directory, string baunVersion) => new()
    {
        [directory / BuildLocator.BuildFileName] = $"""
            #!/usr/bin/env dotnet
            #:package Baun@{baunVersion}

            {BuildFileBody}
            """.ReplaceLineEndings("\n")
    };

    private static Dictionary<AbsolutePath, string> CreateProjectBuild(AbsolutePath directory, string baunVersion) => new()
    {
        [directory / BuildLocator.BuildFolderName / BuildLocator.ProjectFileName] = $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <RootNamespace></RootNamespace>
                <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
                <IsPackable>false</IsPackable>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Baun" Version="{baunVersion}" />
              </ItemGroup>

            </Project>

            """.ReplaceLineEndings("\n"),
        [directory / BuildLocator.BuildFolderName / BuildLocator.BuildFileName] = BuildFileBody.ReplaceLineEndings("\n"),
    };

    /// <summary>
    /// Creates an empty <c>Directory.Build.props</c> and <c>Directory.Build.targets</c> in the <c>build</c> folder
    /// unless they exist, so the build project doesn't import the ones of the repository. Their settings, such as
    /// <c>TreatWarningsAsErrors</c>, analyzers or package metadata, are meant for the repository's own projects. The
    /// files are never overwritten, since the build can use them for its own settings.
    /// </summary>
    private async Task CreateDirectoryBuildFilesAsync(CancellationToken cancellationToken)
    {
        foreach (string name in (string[])["Directory.Build.props", "Directory.Build.targets"])
        {
            AbsolutePath path = BuildFolder / name;

            if (File.Exists(path))
            {
                continue;
            }

            await WriteFileAsync(path, DirectoryBuildFile.ReplaceLineEndings("\n"), cancellationToken);
        }
    }

    private const string DirectoryBuildFile = """
        <Project>

          <!-- Keeps the build from importing the file of the same name in the folders above it. -->

        </Project>

        """;

    /// <summary>
    /// Writes the <c>.editorconfig</c> and <c>_build.csproj.DotSettings</c> of a project build, overwriting existing ones.
    /// </summary>
    private async Task WriteIdeSettingsAsync(CancellationToken cancellationToken)
    {
        // Rider saves .DotSettings files with a BOM, and rewrites one without it when it opens the project.
        var files = new[]
        {
            (".editorconfig", EditorConfig, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)),
            ($"{BuildLocator.ProjectFileName}.DotSettings", DotSettings, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)),
        };

        foreach ((string name, string content, Encoding encoding) in files)
        {
            AbsolutePath path = BuildFolder / name;
            await WriteFileAsync(path, content.ReplaceLineEndings("\n"), encoding, cancellationToken);
        }
    }

    /// <summary>
    /// Steps are written without the default <c>private</c> modifier and as <c>_ => _</c> lambdas, and parameters as
    /// PascalCase fields, so IDEs shouldn't ask for the modifier or warn about the <c>_</c> parameter or the parameter
    /// names.
    /// </summary>
    private const string EditorConfig = """
        [*.cs]
        dotnet_style_require_accessibility_modifiers = omit_if_default
        csharp_default_private_modifier = implicit
        resharper_all_underscore_local_parameter_name_highlighting = none
        resharper_member_can_be_made_static_local_highlighting = none
        resharper_csharp_naming_rule.private_instance_fields = AaBb, _+aaBb, aaBb

        """;

    /// <summary>
    /// The settings of <see cref="EditorConfig"/> for ReSharper and Rider, which don't read <c>.editorconfig</c> when
    /// it's turned off in their options. It's in the exact form Rider saves it in, including the flag that the naming
    /// rules are already migrated, so Rider doesn't rewrite it when it opens the project.
    /// </summary>
    private const string DotSettings = """
        <wpf:ResourceDictionary xml:space="preserve" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:s="clr-namespace:System;assembly=mscorlib" xmlns:ss="urn:shemas-jetbrains-com:settings-storage-xaml" xmlns:wpf="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
        	<s:String x:Key="/Default/CodeInspection/Highlighting/InspectionSeverities/=AllUnderscoreLocalParameterName/@EntryIndexedValue">DO_NOT_SHOW</s:String>
        	<s:String x:Key="/Default/CodeInspection/Highlighting/InspectionSeverities/=MemberCanBeMadeStatic_002ELocal/@EntryIndexedValue">DO_NOT_SHOW</s:String>
        	<s:String x:Key="/Default/CodeStyle/CodeFormatting/CSharpCodeStyle/DEFAULT_INTERNAL_MODIFIER/@EntryValue">Implicit</s:String>
        	<s:String x:Key="/Default/CodeStyle/CodeFormatting/CSharpCodeStyle/DEFAULT_PRIVATE_MODIFIER/@EntryValue">Implicit</s:String>
        	<s:String x:Key="/Default/CodeStyle/Naming/CSharpNaming/PredefinedNamingRules/=PrivateInstanceFields/@EntryIndexedValue">&lt;Policy Inspect="True" Prefix="" Suffix="" Style="AaBb"&gt;&lt;ExtraRule Prefix="_" Suffix="" Style="aaBb" /&gt;&lt;ExtraRule Prefix="" Suffix="" Style="aaBb" /&gt;&lt;/Policy&gt;</s:String>
        	<s:String x:Key="/Default/CodeStyle/Naming/CSharpNaming/UserRules/=4a98fdf6_002D7d98_002D4f5a_002Dafeb_002Dea44ad98c70c/@EntryIndexedValue">&lt;Policy&gt;&lt;Descriptor Staticness="Instance" AccessRightKinds="Private" Description="Instance fields (private)"&gt;&lt;ElementKinds&gt;&lt;Kind Name="FIELD" /&gt;&lt;Kind Name="READONLY_FIELD" /&gt;&lt;/ElementKinds&gt;&lt;/Descriptor&gt;&lt;Policy Inspect="True" WarnAboutPrefixesAndSuffixes="False" Prefix="" Suffix="" Style="AaBb"&gt;&lt;ExtraRule Prefix="_" Suffix="" Style="aaBb" /&gt;&lt;ExtraRule Prefix="" Suffix="" Style="aaBb" /&gt;&lt;/Policy&gt;&lt;/Policy&gt;</s:String>
        	<s:Boolean x:Key="/Default/Environment/SettingsMigration/IsMigratorApplied/=JetBrains_002EReSharper_002EPsi_002ECSharp_002ECodeStyle_002ESettingsUpgrade_002EPredefinedNamingRulesToUserRulesUpgrade/@EntryIndexedValue">True</s:Boolean>
        </wpf:ResourceDictionary>

        """;

    private const string BuildFileBody = """
        [Entry(nameof(Test))]
        partial class Build
        {
            Step Clean => _ => _
                .Executes(() =>
                {
                    Log.Information("Cleaning");
                });

            Step Compile => _ => _
                .DependsOn(Clean)
                .Executes(() =>
                {
                    Log.Information("Compiling");
                });

            Step Test => _ => _
                .DependsOn(Compile)
                .Executes(() =>
                {
                    Log.Information("Testing");
                });
        }

        """;
}
