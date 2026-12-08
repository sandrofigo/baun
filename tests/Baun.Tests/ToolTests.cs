using System.Text.RegularExpressions;
using Baun.CI;
using Baun.Logging;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class ToolTests
{
    [Fact]
    public async Task Logs_the_standard_output_as_debug_and_returns_it()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "Version");

        Assert.Equal(0, result.ExitCode);
        string version = Assert.Single(build.Result!.StandardOutput);
        Assert.Matches(@"^\d+\.\d+\.\d+", version);
        Assert.Matches(new Regex($@"^\d\d:\d\d:\d\d DBG {Regex.Escape(version)}\s*$", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Logs_the_command_as_information()
    {
        var result = await RunAsync(new ToolBuild(), "Version", "--verbosity", "information");

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d INF › dotnet --version\s*$", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Logs_the_command_after_a_greater_than_sign_where_the_console_lacks_unicode()
    {
        var console = new TestConsole().Width(250);
        console.Profile.Capabilities.Unicode = false;

        var exitCode = await new BuildRunner(new ToolBuild(), console, ParameterSources.None, CIProviderType.None)
            .RunAsync(["Version"], TestContext.Current.CancellationToken);

        Assert.Equal(0, exitCode);
        Assert.Contains("INF > dotnet --version", console.Output);
    }

    [Fact]
    public async Task Logs_secrets_as_asterisks_in_the_command_and_the_output()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "Secret");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("INF › dotnet ***", result.Output);
        Assert.Contains(
            build.Result!.StandardOutput.Concat(build.Result.StandardError),
            line => line.Contains(ToolBuild.SecretValue));
        Assert.DoesNotContain(ToolBuild.SecretValue, result.Output);
    }

    [Fact]
    public void Writes_the_command_with_quotes_around_arguments_with_spaces_and_secrets_as_asterisks()
    {
        ToolSettings settings = new ToolSettings("dotnet")
            .WithArguments("pack", "C:/My Projects/App.slnx", "")
            .WithArguments("--api-key").WithSecret("key with spaces");

        Assert.Equal("""dotnet pack "C:/My Projects/App.slnx" "" --api-key ***""", settings.ToString());
    }

    [Fact]
    public void Leaves_the_settings_it_adds_to_unchanged()
    {
        ToolSettings settings = new ToolSettings("git").WithArguments("status");

        ToolSettings other = settings.WithArguments("--short").WithSecret("token");

        Assert.Equal("git status", settings.ToString());
        Assert.Equal("git status --short ***", other.ToString());
    }

    [Fact]
    public async Task Writes_the_output_with_the_logger_of_the_settings()
    {
        var result = await RunAsync(new ToolBuild(), "CustomLogger");

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d ERR v\d+\.\d+\.\d+", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public void Rejects_a_null_logger()
    {
        Assert.Throws<ArgumentNullException>(() => new ToolSettings("dotnet").WithLogger(null!));
        Assert.Throws<ArgumentNullException>(() => Tool.Logger = null!);
    }

    [Fact]
    public void Rejects_an_empty_secret()
    {
        Assert.Throws<ArgumentException>(() => new ToolSettings("dotnet").WithSecret(""));
    }

    [Fact]
    public async Task Hides_the_standard_output_with_verbosity_information()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "Version", "--verbosity", "information");

        Assert.Equal(0, result.ExitCode);
        Assert.DoesNotContain("DBG", result.Output);
        Assert.Single(build.Result!.StandardOutput);
    }

    [Fact]
    public async Task Logs_the_standard_error_as_warnings_and_fails_the_step_for_an_exit_code_other_than_0()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "Unknown");

        Assert.Equal(1, result.ExitCode);
        Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d WRN \S", RegexOptions.Multiline), result.Output);
        Assert.Contains("ERR Step Unknown failed", result.Output);
        Assert.Contains("dotnet failed with exit code", result.Output);
    }

    [Fact]
    public async Task Returns_the_result_for_an_exit_code_other_than_0_with_allow_failure()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "AllowedFailure");

        Assert.Equal(0, result.ExitCode);
        Assert.NotEqual(0, build.Result!.ExitCode);
        Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d WRN \S", RegexOptions.Multiline), result.Output);
        Assert.DoesNotContain("failed with exit code", result.Output);
    }

    [Fact]
    public void Leaves_the_settings_it_allows_to_fail_unchanged()
    {
        ToolSettings settings = new("dotnet");

        ToolSettings other = settings.WithAllowFailure();

        Assert.False(settings.Invocation.AllowFailure);
        Assert.True(other.Invocation.AllowFailure);
    }

    [Fact]
    public async Task Fails_the_step_with_the_name_of_a_tool_that_can_not_be_started()
    {
        var result = await RunAsync(new ToolBuild(), "MissingTool");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("ERR Step MissingTool failed", result.Output);
        Assert.Contains($"Couldn't start {ToolBuild.MissingToolName}. Make sure it's installed and in the PATH.", result.Output);
    }

    [Fact]
    public async Task Throws_when_the_working_directory_does_not_exist()
    {
        AbsolutePath directory = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Tool.RunAsync("dotnet", s => s.WithArguments("--version").WithWorkingDirectory(directory), TestContext.Current.CancellationToken));

        Assert.Equal($"Couldn't start dotnet, because the working directory {directory} doesn't exist.", exception.Message);
    }

    [Fact]
    public void Runs_a_tool_synchronously()
    {
        using var log = new TestLog();

        ToolResult result = Tool.Run("dotnet", s => s.WithArguments("--version"), TestContext.Current.CancellationToken);

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(@"^\d+\.\d+\.\d+", result.StandardOutput[0]);
    }

    [Fact]
    public void Throws_when_a_tool_run_synchronously_fails()
    {
        using var log = new TestLog();

        Assert.Throws<ToolException>(() => Tool.Run("dotnet", s => s.WithArguments("no-such-command-for-baun"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Returns_the_exit_code_of_a_command_run_synchronously_that_allows_failure()
    {
        using var log = new TestLog();

        ToolResult result = Tool.Run("dotnet", s => s.WithArguments("no-such-command-for-baun").WithAllowFailure(), TestContext.Current.CancellationToken);

        Assert.NotEqual(0, result.ExitCode);
    }

    [Fact]
    public void Runs_a_tool_with_a_settings_object()
    {
        using var log = new TestLog();

        ToolSettings settings = new ToolSettings("dotnet").WithArguments("no-such-command-for-baun").WithAllowFailure();

        ToolResult result = Tool.Run(settings, TestContext.Current.CancellationToken);

        Assert.NotEqual(0, result.ExitCode);
    }

    [Fact]
    public void Runs_typed_settings_of_another_tool()
    {
        using var log = new TestLog();

        ToolResult result = Tool.Run(new VersionSettings().Version(), TestContext.Current.CancellationToken);

        Assert.Matches(@"^\d+\.\d+\.\d+", result.StandardOutput[0]);
    }

    private sealed class VersionSettings() : ToolSettings<VersionSettings>("dotnet")
    {
        public VersionSettings Version() => WithArguments("--version");
    }

    [Fact]
    public void Throws_when_the_working_directory_of_a_command_run_synchronously_does_not_exist()
    {
        using var log = new TestLog();

        AbsolutePath directory = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();

        Assert.Throws<InvalidOperationException>(
            () => Tool.Run("dotnet", s => s.WithArguments("--version").WithWorkingDirectory(directory), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Throws_when_the_file_of_a_tool_given_as_a_path_does_not_exist()
    {
        AbsolutePath file = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName() / "tool";

        var exception = await RunOutsideABuildAsync(file);

        Assert.Equal($"Couldn't start {file}, because the file doesn't exist.", exception.Message);
    }

    [Fact]
    public async Task Throws_with_the_reason_of_the_system_when_a_tool_can_not_be_started()
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("Needs a file without the permission to execute it, as on Linux and macOS.");
            return; // Tells the platform analyzer that the rest only runs on Linux and macOS.
        }

        AbsolutePath file = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();
        await File.WriteAllTextAsync(file, "#!/bin/sh\n", TestContext.Current.CancellationToken);
        File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserWrite);

        try
        {
            var exception = await RunOutsideABuildAsync(file);

            Assert.Equal($"Couldn't start {file}: Permission denied.", exception.Message);
        }
        finally
        {
            file.Delete();
        }
    }

    private static async Task<InvalidOperationException> RunOutsideABuildAsync(string fileName)
    {
        using var log = new TestLog();

        return await Assert.ThrowsAsync<InvalidOperationException>(
            () => Tool.RunAsync(fileName, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Runs_in_the_working_directory()
    {
        AbsolutePath directory = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();
        directory.CreateDirectory();

        using var log = new TestLog();

        try
        {
            ToolResult result = await Tool.RunAsync(
                "dotnet",
                s => s.WithArguments("new", "globaljson", "--sdk-version", "10.0.100").WithWorkingDirectory(directory),
                TestContext.Current.CancellationToken);

            Assert.Equal(0, result.ExitCode);
            Assert.True((directory / "global.json").FileExists);
        }
        finally
        {
            directory.Delete();
        }
    }

    [Fact]
    public async Task Sets_environment_variables_for_the_tool()
    {
        const string Name = "BAUN_TEST_SET_4f2a";
        AbsolutePath project = ToolBuild.WriteEchoProject(Name);

        using var log = new TestLog();

        try
        {
            ToolResult result = await Tool.RunAsync(
                ToolBuild.Echo(project).WithEnvironmentVariable(Name, "first").WithEnvironmentVariable(Name, "second value"),
                TestContext.Current.CancellationToken);

            Assert.Contains(result.StandardOutput, line => line.Contains("[second value]"));
        }
        finally
        {
            project.Parent!.Delete();
        }
    }

    [Fact]
    public async Task Removes_an_inherited_environment_variable_set_to_null()
    {
        const string Name = "BAUN_TEST_REMOVE_4f2a";
        AbsolutePath project = ToolBuild.WriteEchoProject(Name);

        using var log = new TestLog();

        Environment.SetEnvironmentVariable(Name, "inherited");

        try
        {
            ToolResult inherited = await Tool.RunAsync(ToolBuild.Echo(project), TestContext.Current.CancellationToken);
            ToolResult removed = await Tool.RunAsync(ToolBuild.Echo(project).WithEnvironmentVariable(Name, null), TestContext.Current.CancellationToken);

            Assert.Contains(inherited.StandardOutput, line => line.Contains("[inherited]"));
            Assert.Contains(removed.StandardOutput, line => line.Contains("[]"));
        }
        finally
        {
            Environment.SetEnvironmentVariable(Name, null);
            project.Parent!.Delete();
        }
    }

    [Fact]
    public async Task Logs_secret_environment_variables_as_asterisks_in_the_output()
    {
        var build = new ToolBuild();

        var result = await RunAsync(build, "SecretEnvironmentVariable");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains(build.Result!.StandardOutput, line => line.Contains($"[{ToolBuild.SecretValue}]"));
        Assert.Contains("[***]", result.Output);
        Assert.DoesNotContain(ToolBuild.SecretValue, result.Output);
    }

    [Fact]
    public void Leaves_the_settings_it_adds_environment_variables_to_unchanged()
    {
        ToolSettings settings = new ToolSettings("git").WithEnvironmentVariable("GIT_PAGER", "cat");

        ToolSettings other = settings.WithSecretEnvironmentVariable("GH_TOKEN", "token");

        Assert.Single(settings.Invocation.Environment);
        Assert.Equal(2, other.Invocation.Environment.Count);
    }

    [Fact]
    public void Rejects_invalid_environment_variables()
    {
        ToolSettings settings = new("dotnet");

        Assert.Throws<ArgumentException>(() => settings.WithEnvironmentVariable("", "value"));
        Assert.Throws<ArgumentException>(() => settings.WithEnvironmentVariable("A=B", "value"));
        Assert.Throws<ArgumentException>(() => settings.WithSecretEnvironmentVariable("NAME", ""));
        Assert.Throws<ArgumentException>(() => settings.WithSecretEnvironmentVariable("=NAME", "value"));
    }

    private static async Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, ParameterSources.None, CIProviderType.None).RunAsync(arguments);

        return (exitCode, console.Output);
    }
}

[Entry(nameof(Version))]
internal sealed partial class ToolBuild
{
    public ToolResult? Result { get; private set; }

    public Step Version => _ => _
        .Executes(async () => Result = await Tool.RunAsync("dotnet", s => s.WithArguments("--version")));

    public const string SecretValue = "baun-test-secret-4f2a";

    // dotnet writes the name of an unknown command, so the secret is in the output too.
    public Step Secret => _ => _
        .Executes(async () =>
        {
            try
            {
                await Tool.RunAsync("dotnet", s => s.WithSecret(SecretValue));
            }
            catch (ToolException exception)
            {
                Result = exception.Result;
                throw;
            }
        });

    public Step SecretEnvironmentVariable => _ => _
        .Executes(async () =>
        {
            const string Name = "BAUN_TEST_SECRET_4f2a";
            AbsolutePath project = WriteEchoProject(Name);

            try
            {
                Result = await Tool.RunAsync(Echo(project).WithSecretEnvironmentVariable(Name, SecretValue));
            }
            finally
            {
                project.Parent!.Delete();
            }
        });

    // MSBuild reads environment variables as properties, so the project writes the value of the variable in brackets.
    public static AbsolutePath WriteEchoProject(string variable)
    {
        AbsolutePath directory = (AbsolutePath)Path.GetTempPath() / Path.GetRandomFileName();
        directory.CreateDirectory();
        AbsolutePath project = directory / "echo.proj";
        File.WriteAllText(project, $"""<Project><Target Name="Echo"><Message Text="[$({variable})]" Importance="high" /></Target></Project>""");
        return project;
    }

    public static ToolSettings Echo(AbsolutePath project) =>
        new ToolSettings("dotnet").WithArguments("msbuild", project, "-nologo", "-t:Echo");

    public Step Unknown => _ => _
        .Executes(async () => Result = await Tool.RunAsync("dotnet", s => s.WithArguments("no-such-command-for-baun")));

    public Step AllowedFailure => _ => _
        .Executes(async () => Result = await Tool.RunAsync("dotnet", s => s.WithArguments("no-such-command-for-baun").WithAllowFailure()));

    public const string MissingToolName = "baun-no-such-tool-4f2a";

    public Step MissingTool => _ => _
        .Executes(async () => Result = await Tool.RunAsync(MissingToolName));

    public Step CustomLogger => _ => _
        .Executes(async () => Result = await Tool.RunAsync("dotnet", s => s.WithArguments("--version").WithLogger(new PrefixLogger())));

    // Writes each line as an error with a "v" in front, to show that a logger picks the level and can change the line.
    private sealed class PrefixLogger : ToolLogger
    {
        protected internal override LogLevel GetLevel(ToolOutputLine line) => LogLevel.Error;

        protected internal override void Write(ToolOutputLine line) => WriteLine(GetLevel(line), "v" + line.Text);
    }
}
