namespace Baun.Tools.DotNet;

/// <summary>
/// Runs <c>dotnet</c> through typed commands such as <see cref="Build"/>, <see cref="Test"/> and <see cref="Pack"/>.
/// The output is written with <see cref="Logger"/>, which logs MSBuild errors and warnings as errors and warnings.
/// </summary>
/// <remarks>
/// Each typed command has its own methods for options, such as <c>Configuration("Release")</c>, and still accepts any
/// argument through <c>Arguments</c> and <c>Secret</c>. Run it with <c>RunAsync</c>, or with <c>Run</c> to wait for
/// <c>dotnet</c> to exit:
/// <code>
/// await DotNet.Pack(Solution).Configuration("Release").Output(ArtifactsDirectory).Version("1.2.3").RunAsync();
/// </code>
/// For other commands, use <see cref="Command"/>.
/// </remarks>
public static class DotNet
{
    /// <summary>
    /// The file name of the tool, <c>dotnet</c>.
    /// </summary>
    public const string FileName = "dotnet";

    private static ToolLogger logger = new DotNetLogger();

    /// <summary>
    /// Gets or sets the logger that commands created afterwards use. Defaults to a <see cref="DotNetLogger"/>. Set it
    /// to a class derived from <see cref="DotNetLogger"/> to change how the output of all <c>dotnet</c> commands is
    /// logged, or call <c>Logger(...)</c> on a command to change it for that command only.
    /// </summary>
    public static ToolLogger Logger
    {
        get => logger;
        set => logger = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Returns a command that runs <c>dotnet</c> with <paramref name="arguments"/>. Add more arguments with
    /// <see cref="ToolCommand.Arguments(string[])"/> if needed, then run it with <see cref="ToolCommand.RunAsync"/>.
    /// </summary>
    /// <param name="arguments">The arguments. An argument with spaces doesn't need quotes.</param>
    public static ToolCommand Command(params string[] arguments) =>
        Tool.Command(FileName).Logger(Logger).Arguments(arguments);

    /// <summary>
    /// Returns a <c>dotnet build</c> command.
    /// </summary>
    /// <param name="target">The project or solution to build, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetBuildCommand Build(string? target = null) => new(Verb("build", target));

    /// <summary>
    /// Returns a <c>dotnet test</c> command.
    /// </summary>
    /// <param name="target">
    /// The project or solution to test, or <see langword="null"/> for the one in the working directory. With
    /// Microsoft.Testing.Platform, leave it out and use <see cref="DotNetTestCommand.Solution"/> or
    /// <see cref="DotNetTestCommand.Project"/> instead.
    /// </param>
    public static DotNetTestCommand Test(string? target = null) => new(Verb("test", target));

    /// <summary>
    /// Returns a <c>dotnet pack</c> command.
    /// </summary>
    /// <param name="target">The project or solution to pack, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetPackCommand Pack(string? target = null) => new(Verb("pack", target));

    /// <summary>
    /// Returns a <c>dotnet publish</c> command.
    /// </summary>
    /// <param name="target">The project or solution to publish, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetPublishCommand Publish(string? target = null) => new(Verb("publish", target));

    /// <summary>
    /// Returns a <c>dotnet restore</c> command.
    /// </summary>
    /// <param name="target">The project or solution to restore, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetRestoreCommand Restore(string? target = null) => new(Verb("restore", target));

    /// <summary>
    /// Returns a <c>dotnet clean</c> command.
    /// </summary>
    /// <param name="target">The project or solution to clean, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetCleanCommand Clean(string? target = null) => new(Verb("clean", target));

    /// <summary>
    /// Returns a <c>dotnet run</c> command. Pass arguments to the app with <see cref="DotNetRunCommand.ApplicationArguments"/>.
    /// </summary>
    /// <param name="project">The project to run, or <see langword="null"/> for the one in the working directory.</param>
    public static DotNetRunCommand Run(string? project = null) =>
        new(project is null ? Command("run") : Command("run", "--project", project));

    /// <summary>
    /// Returns a <c>dotnet nuget push</c> command.
    /// </summary>
    /// <param name="package">The package to push, or a pattern such as <c>artifacts/*.nupkg</c>.</param>
    public static DotNetNuGetPushCommand NuGetPush(string package)
    {
        ArgumentException.ThrowIfNullOrEmpty(package);

        return new(Command("nuget", "push", package));
    }

    private static ToolCommand Verb(string verb, string? target) =>
        target is null ? Command(verb) : Command(verb, target);
}
