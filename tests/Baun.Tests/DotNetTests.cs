using System.Text.RegularExpressions;
using Baun.CI;
using Baun.Logging;
using Baun.Tools.DotNet;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class DotNetTests
{
    [Fact]
    public void Builds_typed_settings_with_their_options()
    {
        Assert.Equal(
            "dotnet pack App.slnx --configuration Release --output \"C:/My Artifacts\" -p:Version=1.2.3 -p:ContinuousIntegrationBuild=true",
            new DotNetPackSettings().Solution("App.slnx")
                .Configuration("Release")
                .Output("C:/My Artifacts")
                .Version("1.2.3")
                .ContinuousIntegrationBuild()
                .ToString());

        Assert.Equal("dotnet build -p:Version=1.2.3 -p:ContinuousIntegrationBuild=false -p:DebugType=embedded", new DotNetBuildSettings().Version("1.2.3").ContinuousIntegrationBuild(false).Property("DebugType", "embedded").ToString());

        Assert.Equal(
            "dotnet build -p:FileVersion=1.2.3.4 -p:AssemblyVersion=1.0.0.0 -p:InformationalVersion=1.2.3+abc1234 \"-p:Copyright=Copyright (c) Me\" -p:Deterministic=true",
            new DotNetBuildSettings()
                .FileVersion("1.2.3.4")
                .AssemblyVersion("1.0.0.0")
                .InformationalVersion("1.2.3+abc1234")
                .Copyright("Copyright (c) Me")
                .Deterministic()
                .ToString());

        Assert.Equal(
            "dotnet test --solution App.slnx --configuration Debug --no-build --verbosity minimal",
            new DotNetTestSettings().Solution("App.slnx").Configuration("Debug").NoBuild().Verbosity(DotNetVerbosity.Minimal).ToString());

        Assert.Equal("dotnet build --framework net10.0 --runtime linux-x64 --no-restore", new DotNetBuildSettings().Framework("net10.0").Runtime("linux-x64").NoRestore().ToString());
        Assert.Equal("dotnet build -p:Deterministic=false", new DotNetBuildSettings().Deterministic(false).ToString());
        Assert.Equal("dotnet build --self-contained", new DotNetBuildSettings().SelfContained().ToString());
        Assert.Equal("dotnet build --no-self-contained", new DotNetBuildSettings().SelfContained(false).ToString());
        Assert.Equal("dotnet publish App.csproj --no-self-contained",new DotNetPublishSettings().Project("App.csproj").SelfContained(false).ToString());
        Assert.Equal("dotnet restore", new DotNetRestoreSettings().ToString());
        Assert.Equal("dotnet clean App.slnx", new DotNetCleanSettings().Solution("App.slnx").ToString());
        Assert.Equal(
            "dotnet clean --configuration Release --framework net10.0 --output out --runtime linux-x64",
            new DotNetCleanSettings().Configuration("Release").Framework("net10.0").Output("out").Runtime("linux-x64").ToString());
        Assert.Equal("dotnet restore --runtime linux-x64 --verbosity quiet", new DotNetRestoreSettings().Runtime("linux-x64").Verbosity(DotNetVerbosity.Quiet).ToString());

        Assert.Equal("dotnet run", new DotNetRunSettings().ToString());
        Assert.Equal("dotnet run --configuration Release --project App.csproj", new DotNetRunSettings().Configuration("Release").Project("App.csproj").ToString());
        Assert.Equal(
            "dotnet run --project App.csproj --configuration Release --framework net10.0 --no-build --environment \"GREETING=Hello World\" -- --name Baun",
            new DotNetRunSettings().Project("App.csproj")
                .Configuration("Release")
                .Framework("net10.0")
                .NoBuild()
                .Environment("GREETING", "Hello World")
                .ApplicationArguments("--name", "Baun")
                .ToString());
        Assert.Equal(
            "dotnet run --file app.cs --launch-profile Dev --no-launch-profile --device emulator --list-devices --interactive --no-restore --no-cache",
            new DotNetRunSettings()
                .File("app.cs")
                .LaunchProfile("Dev")
                .NoLaunchProfile()
                .Device("emulator")
                .ListDevices()
                .Interactive()
                .NoRestore()
                .NoCache()
                .ToString());
        Assert.Equal(
            "dotnet run --no-self-contained --arch x64 --os linux --runtime linux-x64 --disable-build-servers --artifacts-path artifacts --verbosity minimal -p:Version=1.2.3",
            new DotNetRunSettings()
                .SelfContained(false)
                .Arch("x64")
                .Os("linux")
                .Runtime("linux-x64")
                .DisableBuildServers()
                .ArtifactsPath("artifacts")
                .Verbosity(DotNetVerbosity.Minimal)
                .Version("1.2.3")
                .ToString());
    }

    [Fact]
    public void Builds_typed_tool_settings_with_their_options()
    {
        Assert.Equal(
            "dotnet tool install dotnetsay --global --tool-path tools --version 3.0.3 --configfile nuget.config --tool-manifest manifest.json --add-source extra --source feed --framework net10.0 --prerelease",
            new DotNetToolInstallSettings("dotnetsay")
                .Global()
                .ToolPath("tools")
                .Version("3.0.3")
                .ConfigFile("nuget.config")
                .ToolManifest("manifest.json")
                .AddSource("extra")
                .Source("feed")
                .Framework("net10.0")
                .Prerelease()
                .ToString());
        Assert.Equal(
            "dotnet tool install dotnetsay@3.0.3 --local --disable-parallel --ignore-failed-sources --no-http-cache --interactive --verbosity minimal --allow-downgrade --arch x64 --create-manifest-if-needed false --allow-roll-forward",
            new DotNetToolInstallSettings("dotnetsay@3.0.3")
                .Local()
                .DisableParallel()
                .IgnoreFailedSources()
                .NoHttpCache()
                .Interactive()
                .Verbosity(DotNetVerbosity.Minimal)
                .AllowDowngrade()
                .Arch("x64")
                .CreateManifestIfNeeded(false)
                .AllowRollForward()
                .ToString());

        Assert.Equal(
            "dotnet tool uninstall dotnetsay --global --local --tool-path tools --tool-manifest manifest.json",
            new DotNetToolUninstallSettings("dotnetsay").Global().Local().ToolPath("tools").ToolManifest("manifest.json").ToString());

        Assert.Equal("dotnet tool update --all --local", new DotNetToolUpdateSettings().All().Local().ToString());
        Assert.Equal(
            "dotnet tool update dotnetsay --global --tool-path tools --version 3.0.3 --configfile nuget.config --tool-manifest manifest.json --add-source extra --source feed --framework net10.0 --prerelease --disable-parallel --ignore-failed-sources --no-http-cache --interactive --verbosity quiet --allow-downgrade",
            new DotNetToolUpdateSettings().Package("dotnetsay")
                .Global()
                .ToolPath("tools")
                .Version("3.0.3")
                .ConfigFile("nuget.config")
                .ToolManifest("manifest.json")
                .AddSource("extra")
                .Source("feed")
                .Framework("net10.0")
                .Prerelease()
                .DisableParallel()
                .IgnoreFailedSources()
                .NoHttpCache()
                .Interactive()
                .Verbosity(DotNetVerbosity.Quiet)
                .AllowDowngrade()
                .ToString());

        Assert.Equal("dotnet tool list --local --format json", new DotNetToolListSettings().Local().Format(DotNetToolListFormat.Json).ToString());
        Assert.Equal("dotnet tool list dotnetsay --global --tool-path tools --format table", new DotNetToolListSettings().Package("dotnetsay").Global().ToolPath("tools").Format(DotNetToolListFormat.Table).ToString());

        Assert.Equal(
            "dotnet tool run dotnet-ef --allow-roll-forward -- migrations add \"Initial Create\"",
            new DotNetToolRunSettings("dotnet-ef").AllowRollForward().ToolArguments("migrations", "add", "Initial Create").ToString());

        Assert.Equal(
            "dotnet tool restore --configfile nuget.config --add-source extra --tool-manifest manifest.json --verbosity detailed --disable-parallel --ignore-failed-sources --no-http-cache --interactive",
            new DotNetToolRestoreSettings()
                .ConfigFile("nuget.config")
                .AddSource("extra")
                .ToolManifest("manifest.json")
                .Verbosity(DotNetVerbosity.Detailed)
                .DisableParallel()
                .IgnoreFailedSources()
                .NoHttpCache()
                .Interactive()
                .ToString());

        Assert.Equal("dotnet tool search format --detail --skip 10 --take 5 --prerelease", new DotNetToolSearchSettings("format").Detail().Skip(10).Take(5).Prerelease().ToString());

        Assert.Equal(
            "dotnet tool execute dotnetsay --version 3.0.3 --allow-roll-forward --prerelease --configfile nuget.config --source feed --add-source extra --verbosity normal --disable-parallel --ignore-failed-sources --no-http-cache --interactive -- Hello",
            new DotNetToolExecuteSettings("dotnetsay")
                .Version("3.0.3")
                .AllowRollForward()
                .Prerelease()
                .ConfigFile("nuget.config")
                .Source("feed")
                .AddSource("extra")
                .Verbosity(DotNetVerbosity.Normal)
                .DisableParallel()
                .IgnoreFailedSources()
                .NoHttpCache()
                .Interactive()
                .ToolArguments("Hello")
                .ToString());
    }

    [Fact]
    public void Rejects_missing_required_values()
    {
        Assert.Throws<ArgumentException>(() => new DotNetNuGetPushSettings(""));
        Assert.Throws<ArgumentException>(() => new DotNetToolInstallSettings(""));
        Assert.Throws<ArgumentException>(() => new DotNetToolUninstallSettings(""));
        Assert.Throws<ArgumentException>(() => new DotNetToolRunSettings(""));
        Assert.Throws<ArgumentException>(() => new DotNetToolSearchSettings(""));
        Assert.Throws<ArgumentException>(() => new DotNetToolExecuteSettings(""));
        Assert.Throws<ArgumentException>(() => DotNet.ToolInstall("", cancellationToken: TestContext.Current.CancellationToken));
        Assert.Throws<ArgumentException>(() => new DotNetPackSettings().Solution(""));
    }

    [Fact]
    public void Adds_extra_arguments_in_the_order_of_the_calls()
    {
        Assert.Equal(
            "dotnet pack App.slnx --nologo --no-restore",
            new DotNetPackSettings().Solution("App.slnx").WithArguments("--nologo").NoRestore().ToString());
    }

    [Fact]
    public void Takes_more_arguments_and_secrets_after_typed_options()
    {
        DotNetNuGetPushSettings push = new DotNetNuGetPushSettings("App.1.0.0.nupkg")
            .ApiKey("key")
            .Source("https://api.nuget.org/v3/index.json")
            .SkipDuplicate()
            .WithArguments("--timeout", "600")
            .WithSecret("other");

        Assert.Equal(
            "dotnet nuget push App.1.0.0.nupkg --api-key *** --source https://api.nuget.org/v3/index.json --skip-duplicate --timeout 600 ***",
            push.ToString());
    }

    [Fact]
    public void Leaves_the_settings_it_adds_to_unchanged()
    {
        DotNetBuildSettings build = new DotNetBuildSettings().Solution("App.slnx");

        DotNetBuildSettings release = build.Configuration("Release");

        Assert.Equal("dotnet build App.slnx", build.ToString());
        Assert.Equal("dotnet build App.slnx --configuration Release", release.ToString());
    }

    [Theory]
    [InlineData(@"C:\src\Program.cs(3,1): error CS1002: ; expected [C:\src\App.csproj]", LogLevel.Error)]
    [InlineData(@"C:\Program Files\dotnet\sdk\10.0.100\Microsoft.NET.Sdk.targets(10,5): warning NETSDK1138: The target framework is out of support.", LogLevel.Warning)]
    [InlineData("error: Response status code does not indicate success: 403 (Forbidden).", LogLevel.Error)]
    [InlineData("warn : The package already exists.", LogLevel.Warning)]
    [InlineData("    0 Warning(s)", LogLevel.Debug)]
    [InlineData("Build succeeded with 2 warning(s) in 3.1s", LogLevel.Debug)]
    [InlineData("  App -> C:\\src\\bin\\Release\\net10.0\\App.dll", LogLevel.Debug)]
    public void Logs_errors_and_warnings_of_msbuild_and_nuget_as_such(string text, LogLevel level)
    {
        Assert.Equal(level, new DotNetLogger().GetLevel(new ToolOutputLine(ToolStream.StandardOutput, text)));
    }

    [Fact]
    public void Logs_other_lines_of_the_standard_error_as_warnings()
    {
        Assert.Equal(LogLevel.Warning, new DotNetLogger().GetLevel(new ToolOutputLine(ToolStream.StandardError, "Something")));
    }

    [Fact]
    public async Task Writes_the_output_with_a_logger_derived_from_the_dotnet_logger()
    {
        var result = await RunAsync(new DotNetBuild(() => DotNet.CommandAsync(s => s.WithArguments("--version").WithLogger(new VersionLogger()))));

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d INF \d+\.\d+\.\d+", RegexOptions.Multiline), result.Output);
    }

    [Fact]
    public async Task Writes_the_output_of_all_commands_with_the_logger_set_for_dotnet()
    {
        ToolLogger previous = DotNet.Logger;
        DotNet.Logger = new VersionLogger();

        try
        {
            var result = await RunAsync(new DotNetBuild(() => DotNet.CommandAsync(s => s.WithArguments("--version"))));

            Assert.Equal(0, result.ExitCode);
            Assert.Matches(new Regex(@"^\d\d:\d\d:\d\d INF \d+\.\d+\.\d+", RegexOptions.Multiline), result.Output);
        }
        finally
        {
            DotNet.Logger = previous;
        }
    }

    [Fact]
    public async Task Allows_a_typed_command_to_fail()
    {
        var result = await RunAsync(new DotNetBuild(() => DotNet.BuildAsync(s => s.Project("no-such-project-for-baun.csproj").WithAllowFailure())));

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("MSB1009", result.Output);
    }

    [Fact]
    public void Runs_dotnet_synchronously()
    {
        using var log = new TestLog();

        ToolResult result = DotNet.Command(s => s.WithArguments("--version"), TestContext.Current.CancellationToken);

        Assert.Matches(@"^\d+\.\d+\.\d+", result.StandardOutput[0]);
    }

    [Fact]
    public void Runs_a_typed_command_synchronously_with_a_settings_object()
    {
        using var log = new TestLog();

        var settings = new DotNetBuildSettings().Project("no-such-project-for-baun.csproj").WithAllowFailure();

        ToolResult result = DotNet.Build(settings, TestContext.Current.CancellationToken);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(result.StandardOutput, line => line.Contains("MSB1009", StringComparison.Ordinal));
    }

    [Fact]
    public void Runs_a_dotnet_tool_command()
    {
        using var log = new TestLog();

        ToolResult result = DotNet.ToolList(s => s.Global(), TestContext.Current.CancellationToken);

        Assert.Equal(0, result.ExitCode);
    }

    [Fact]
    public void Rejects_a_null_logger()
    {
        Assert.Throws<ArgumentNullException>(() => DotNet.Logger = null!);
    }

    private static async Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, ParameterSources.None, CIProviderType.None).RunAsync(["Run"]);

        return (exitCode, console.Output);
    }

    // Logs the version that dotnet --version writes as information, and leaves other lines to the dotnet logger.
    private sealed class VersionLogger : DotNetLogger
    {
        protected internal override LogLevel GetLevel(ToolOutputLine line) =>
            Regex.IsMatch(line.Text, @"^\d+\.\d+\.\d+") ? LogLevel.Information : base.GetLevel(line);
    }
}

[Entry(nameof(Run))]
internal sealed partial class DotNetBuild(Func<Task<ToolResult>> invoke)
{
    public Step Run => _ => _
        .Executes(async () => await invoke());
}
