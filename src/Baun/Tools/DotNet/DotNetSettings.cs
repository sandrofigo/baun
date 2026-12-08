using System.Globalization;
using System.Runtime.CompilerServices;
using static Baun.Tools.DotNet.DotNetArgument;

namespace Baun.Tools.DotNet;

/// <summary>
/// The settings of <c>dotnet build</c>, run by <see cref="DotNet.Build(DotNetBuildSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetBuildSettings : DotNetMSBuildSettings<DotNetBuildSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet build</c>.
    /// </summary>
    public DotNetBuildSettings()
        : base("build")
    {
    }

    /// <summary>
    /// Adds the project to build, or the directory that contains it, instead of the one in the working directory.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetBuildSettings Project(string project) => WithArguments(Required(project));

    /// <summary>
    /// Adds the solution to build instead of the one in the working directory.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetBuildSettings Solution(string solution) => WithArguments(Required(solution));

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetBuildSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetBuildSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory to put the built files in.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetBuildSettings Output(string directory) => WithArguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetBuildSettings NoRestore() => WithArguments("--no-restore");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>: whether to include the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetBuildSettings SelfContained(bool selfContained = true) =>
        WithArguments(selfContained ? "--self-contained" : "--no-self-contained");
}

/// <summary>
/// The settings of <c>dotnet test</c>, run by <see cref="DotNet.Test(DotNetTestSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetTestSettings : DotNetMSBuildSettings<DotNetTestSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet test</c>.
    /// </summary>
    public DotNetTestSettings()
        : base("test")
    {
    }

    /// <summary>
    /// Adds <c>--solution</c>, the solution to test with Microsoft.Testing.Platform.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetTestSettings Solution(string solution) => WithArguments("--solution", solution);

    /// <summary>
    /// Adds <c>--project</c>, the project to test with Microsoft.Testing.Platform.
    /// </summary>
    /// <param name="project">The path of the project.</param>
    public DotNetTestSettings Project(string project) => WithArguments("--project", project);

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetTestSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetTestSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetTestSettings NoRestore() => WithArguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the tests run without building first.
    /// </summary>
    public DotNetTestSettings NoBuild() => WithArguments("--no-build");
}

/// <summary>
/// The settings of <c>dotnet pack</c>, run by <see cref="DotNet.Pack(DotNetPackSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetPackSettings : DotNetMSBuildSettings<DotNetPackSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet pack</c>.
    /// </summary>
    public DotNetPackSettings()
        : base("pack")
    {
    }

    /// <summary>
    /// Adds the project to pack, or the directory that contains it, instead of the one in the working directory.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetPackSettings Project(string project) => WithArguments(Required(project));

    /// <summary>
    /// Adds the solution to pack instead of the one in the working directory.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetPackSettings Solution(string solution) => WithArguments(Required(solution));

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetPackSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--output</c>, the directory to put the packages in.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetPackSettings Output(string directory) => WithArguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetPackSettings NoRestore() => WithArguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the packages are created without building first.
    /// </summary>
    public DotNetPackSettings NoBuild() => WithArguments("--no-build");
}

/// <summary>
/// The settings of <c>dotnet publish</c>, run by <see cref="DotNet.Publish(DotNetPublishSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetPublishSettings : DotNetMSBuildSettings<DotNetPublishSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet publish</c>.
    /// </summary>
    public DotNetPublishSettings()
        : base("publish")
    {
    }

    /// <summary>
    /// Adds the project to publish, or the directory that contains it, instead of the one in the working directory.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetPublishSettings Project(string project) => WithArguments(Required(project));

    /// <summary>
    /// Adds the solution to publish instead of the one in the working directory.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetPublishSettings Solution(string solution) => WithArguments(Required(solution));

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetPublishSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetPublishSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory to publish to.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetPublishSettings Output(string directory) => WithArguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetPublishSettings NoRestore() => WithArguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the files are published without building first.
    /// </summary>
    public DotNetPublishSettings NoBuild() => WithArguments("--no-build");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>: whether to publish the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetPublishSettings SelfContained(bool selfContained = true) =>
        WithArguments(selfContained ? "--self-contained" : "--no-self-contained");
}

/// <summary>
/// The settings of <c>dotnet restore</c>, run by <see cref="DotNet.Restore(DotNetRestoreSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetRestoreSettings : DotNetMSBuildSettings<DotNetRestoreSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet restore</c>.
    /// </summary>
    public DotNetRestoreSettings()
        : base("restore")
    {
    }

    /// <summary>
    /// Adds the project to restore, or the directory that contains it, instead of the one in the working directory.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetRestoreSettings Project(string project) => WithArguments(Required(project));

    /// <summary>
    /// Adds the solution to restore instead of the one in the working directory.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetRestoreSettings Solution(string solution) => WithArguments(Required(solution));
}

/// <summary>
/// The settings of <c>dotnet clean</c>, run by <see cref="DotNet.Clean(DotNetCleanSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetCleanSettings : DotNetMSBuildSettings<DotNetCleanSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet clean</c>.
    /// </summary>
    public DotNetCleanSettings()
        : base("clean")
    {
    }

    /// <summary>
    /// Adds the project to clean, or the directory that contains it, instead of the one in the working directory.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetCleanSettings Project(string project) => WithArguments(Required(project));

    /// <summary>
    /// Adds the solution to clean instead of the one in the working directory.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetCleanSettings Solution(string solution) => WithArguments(Required(solution));

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The configuration to clean.</param>
    public DotNetCleanSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework to clean.</param>
    public DotNetCleanSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory with the built files to clean.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetCleanSettings Output(string directory) => WithArguments("--output", directory);
}

/// <summary>
/// The settings of <c>dotnet run</c>, run by <see cref="DotNet.Run(DotNetRunSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetRunSettings : DotNetMSBuildSettings<DotNetRunSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet run</c>.
    /// </summary>
    public DotNetRunSettings()
        : base("run")
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetRunSettings Configuration(string configuration) => WithArguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--project</c>, the project to run, or the directory that contains it.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetRunSettings Project(string project) => WithArguments("--project", project);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetRunSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--file</c>, the file-based app to run, such as <c>app.cs</c>.
    /// </summary>
    /// <param name="file">The path of the file.</param>
    public DotNetRunSettings File(string file) => WithArguments("--file", file);

    /// <summary>
    /// Adds <c>--launch-profile</c>, the launch profile to run with.
    /// </summary>
    /// <param name="launchProfile">The name of the launch profile.</param>
    public DotNetRunSettings LaunchProfile(string launchProfile) => WithArguments("--launch-profile", launchProfile);

    /// <summary>
    /// Adds <c>--no-launch-profile</c>, so the app runs without a launch profile.
    /// </summary>
    public DotNetRunSettings NoLaunchProfile() => WithArguments("--no-launch-profile");

    /// <summary>
    /// Adds <c>--device</c>, the device to run the app on.
    /// </summary>
    /// <param name="device">The identifier of the device.</param>
    public DotNetRunSettings Device(string device) => WithArguments("--device", device);

    /// <summary>
    /// Adds <c>--list-devices</c>, so the command lists the devices the app can run on instead of running it.
    /// </summary>
    public DotNetRunSettings ListDevices() => WithArguments("--list-devices");

    /// <summary>
    /// Adds <c>--no-build</c>, so the app runs without building first.
    /// </summary>
    public DotNetRunSettings NoBuild() => WithArguments("--no-build");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetRunSettings Interactive() => WithArguments("--interactive");

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetRunSettings NoRestore() => WithArguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-cache</c>, so the app is always built before it runs, even when it's up to date.
    /// </summary>
    public DotNetRunSettings NoCache() => WithArguments("--no-cache");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>: whether to include the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetRunSettings SelfContained(bool selfContained = true) =>
        WithArguments(selfContained ? "--self-contained" : "--no-self-contained");

    /// <summary>
    /// Adds <c>--arch</c>, the target architecture, such as <c>x64</c>.
    /// </summary>
    /// <param name="architecture">The target architecture.</param>
    public DotNetRunSettings Arch(string architecture) => WithArguments("--arch", architecture);

    /// <summary>
    /// Adds <c>--os</c>, the target operating system, such as <c>linux</c>.
    /// </summary>
    /// <param name="os">The target operating system.</param>
    public DotNetRunSettings Os(string os) => WithArguments("--os", os);

    /// <summary>
    /// Adds <c>--disable-build-servers</c>, so the build doesn't use persistent build servers.
    /// </summary>
    public DotNetRunSettings DisableBuildServers() => WithArguments("--disable-build-servers");

    /// <summary>
    /// Adds <c>--artifacts-path</c>, the directory to put all output of the project in.
    /// </summary>
    /// <param name="directory">The artifacts directory.</param>
    public DotNetRunSettings ArtifactsPath(string directory) => WithArguments("--artifacts-path", directory);

    /// <summary>
    /// Adds <c>--environment name=value</c>, which sets an environment variable of the app.
    /// </summary>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value of the environment variable.</param>
    public DotNetRunSettings Environment(string name, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        return WithArguments("--environment", $"{name}={value}");
    }

    /// <summary>
    /// Adds <c>--</c> and <paramref name="arguments"/>, which are passed to the app. Call it last, since every argument
    /// after it goes to the app.
    /// </summary>
    /// <param name="arguments">The arguments of the app.</param>
    public DotNetRunSettings ApplicationArguments(params string[] arguments) => WithArguments("--").WithArguments(arguments);
}

/// <summary>
/// The settings of <c>dotnet nuget push</c>, run by <see cref="DotNet.NuGetPush(DotNetNuGetPushSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetNuGetPushSettings : ToolSettings<DotNetNuGetPushSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet nuget push</c>.
    /// </summary>
    /// <param name="package">The package to push, or a pattern such as <c>artifacts/*.nupkg</c>.</param>
    public DotNetNuGetPushSettings(string package)
        : base(DotNet.FileName, "nuget", "push", Required(package))
    {
    }

    /// <summary>
    /// Adds <c>--api-key</c> with <paramref name="apiKey"/> as a secret, so it's logged as <c>***</c>.
    /// </summary>
    /// <param name="apiKey">The API key of the package source.</param>
    public DotNetNuGetPushSettings ApiKey(string apiKey) => WithArguments("--api-key").WithSecret(apiKey);

    /// <summary>
    /// Adds <c>--source</c>, the package source to push to, such as <c>https://api.nuget.org/v3/index.json</c>.
    /// </summary>
    /// <param name="source">The URL or name of the package source.</param>
    public DotNetNuGetPushSettings Source(string source) => WithArguments("--source", source);

    /// <summary>
    /// Adds <c>--skip-duplicate</c>, so a package whose version already exists is skipped instead of failing the push.
    /// </summary>
    public DotNetNuGetPushSettings SkipDuplicate() => WithArguments("--skip-duplicate");
}

/// <summary>
/// The settings of <c>dotnet tool install</c>, run by <see cref="DotNet.ToolInstall(DotNetToolInstallSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolInstallSettings : ToolSettings<DotNetToolInstallSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool install</c>.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    public DotNetToolInstallSettings(string package)
        : base(DotNet.FileName, "tool", "install", Required(package))
    {
    }

    /// <summary>
    /// Adds <c>--global</c>, so the tool is installed for the current user instead of in the local tool manifest.
    /// </summary>
    public DotNetToolInstallSettings Global() => WithArguments("--global");

    /// <summary>
    /// Adds <c>--local</c>, so the tool is installed in the local tool manifest.
    /// </summary>
    public DotNetToolInstallSettings Local() => WithArguments("--local");

    /// <summary>
    /// Adds <c>--tool-path</c>, the directory to install the tool in.
    /// </summary>
    /// <param name="directory">The directory.</param>
    public DotNetToolInstallSettings ToolPath(string directory) => WithArguments("--tool-path", directory);

    /// <summary>
    /// Adds <c>--version</c>, the version of the tool package, such as <c>1.2.3</c>.
    /// </summary>
    /// <param name="version">The version.</param>
    public DotNetToolInstallSettings Version(string version) => WithArguments("--version", version);

    /// <summary>
    /// Adds <c>--configfile</c>, the NuGet configuration file to use.
    /// </summary>
    /// <param name="file">The path of the NuGet configuration file.</param>
    public DotNetToolInstallSettings ConfigFile(string file) => WithArguments("--configfile", file);

    /// <summary>
    /// Adds <c>--tool-manifest</c>, the local tool manifest to use.
    /// </summary>
    /// <param name="manifest">The path of the manifest file.</param>
    public DotNetToolInstallSettings ToolManifest(string manifest) => WithArguments("--tool-manifest", manifest);

    /// <summary>
    /// Adds <c>--add-source</c>, a package source to use in addition to the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolInstallSettings AddSource(string source) => WithArguments("--add-source", source);

    /// <summary>
    /// Adds <c>--source</c>, a package source to use instead of the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolInstallSettings Source(string source) => WithArguments("--source", source);

    /// <summary>
    /// Adds <c>--framework</c>, the target framework to install the tool for, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetToolInstallSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--prerelease</c>, so prerelease packages are included.
    /// </summary>
    public DotNetToolInstallSettings Prerelease() => WithArguments("--prerelease");

    /// <summary>
    /// Adds <c>--disable-parallel</c>, so projects aren't restored in parallel.
    /// </summary>
    public DotNetToolInstallSettings DisableParallel() => WithArguments("--disable-parallel");

    /// <summary>
    /// Adds <c>--ignore-failed-sources</c>, so failing package sources are warnings instead of errors.
    /// </summary>
    public DotNetToolInstallSettings IgnoreFailedSources() => WithArguments("--ignore-failed-sources");

    /// <summary>
    /// Adds <c>--no-http-cache</c>, so packages and HTTP requests aren't cached.
    /// </summary>
    public DotNetToolInstallSettings NoHttpCache() => WithArguments("--no-http-cache");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetToolInstallSettings Interactive() => WithArguments("--interactive");

    /// <summary>
    /// Adds <c>--verbosity</c>, which sets how much MSBuild writes.
    /// </summary>
    /// <param name="verbosity">The verbosity.</param>
    public DotNetToolInstallSettings Verbosity(DotNetVerbosity verbosity) => WithArguments("--verbosity", verbosity.ToArgument());

    /// <summary>
    /// Adds <c>--allow-downgrade</c>, so the tool can be changed to a lower version.
    /// </summary>
    public DotNetToolInstallSettings AllowDowngrade() => WithArguments("--allow-downgrade");

    /// <summary>
    /// Adds <c>--arch</c>, the target architecture, such as <c>x64</c>.
    /// </summary>
    /// <param name="architecture">The target architecture.</param>
    public DotNetToolInstallSettings Arch(string architecture) => WithArguments("--arch", architecture);

    /// <summary>
    /// Adds <c>--create-manifest-if-needed</c>: whether to create a local tool manifest if none is found, which
    /// <c>dotnet tool install</c> does by default.
    /// </summary>
    /// <param name="createManifestIfNeeded">Whether to create a manifest.</param>
    public DotNetToolInstallSettings CreateManifestIfNeeded(bool createManifestIfNeeded = true) =>
        WithArguments("--create-manifest-if-needed", createManifestIfNeeded ? "true" : "false");

    /// <summary>
    /// Adds <c>--allow-roll-forward</c>, so the tool can run on a newer .NET runtime if the one it targets isn't installed.
    /// </summary>
    public DotNetToolInstallSettings AllowRollForward() => WithArguments("--allow-roll-forward");
}

/// <summary>
/// The settings of <c>dotnet tool uninstall</c>, run by <see cref="DotNet.ToolUninstall(DotNetToolUninstallSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolUninstallSettings : ToolSettings<DotNetToolUninstallSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool uninstall</c>.
    /// </summary>
    /// <param name="package">The package of the tool.</param>
    public DotNetToolUninstallSettings(string package)
        : base(DotNet.FileName, "tool", "uninstall", Required(package))
    {
    }

    /// <summary>
    /// Adds <c>--global</c>, so the tool is uninstalled for the current user instead of from the local tool manifest.
    /// </summary>
    public DotNetToolUninstallSettings Global() => WithArguments("--global");

    /// <summary>
    /// Adds <c>--local</c>, so the tool is removed from the local tool manifest.
    /// </summary>
    public DotNetToolUninstallSettings Local() => WithArguments("--local");

    /// <summary>
    /// Adds <c>--tool-path</c>, the directory that contains the tool.
    /// </summary>
    /// <param name="directory">The directory.</param>
    public DotNetToolUninstallSettings ToolPath(string directory) => WithArguments("--tool-path", directory);

    /// <summary>
    /// Adds <c>--tool-manifest</c>, the local tool manifest to use.
    /// </summary>
    /// <param name="manifest">The path of the manifest file.</param>
    public DotNetToolUninstallSettings ToolManifest(string manifest) => WithArguments("--tool-manifest", manifest);
}

/// <summary>
/// The settings of <c>dotnet tool update</c>, run by <see cref="DotNet.ToolUpdate(DotNetToolUpdateSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolUpdateSettings : ToolSettings<DotNetToolUpdateSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool update</c>.
    /// </summary>
    public DotNetToolUpdateSettings()
        : base(DotNet.FileName, "tool", "update")
    {
    }

    /// <summary>
    /// Adds the package of the tool to update, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>, instead of all tools with <see cref="All"/>.
    /// </summary>
    /// <param name="package">The package of the tool.</param>
    public DotNetToolUpdateSettings Package(string package) => WithArguments(Required(package));

    /// <summary>
    /// Adds <c>--global</c>, so the tool is updated for the current user instead of in the local tool manifest.
    /// </summary>
    public DotNetToolUpdateSettings Global() => WithArguments("--global");

    /// <summary>
    /// Adds <c>--local</c>, so the tool is updated in the local tool manifest.
    /// </summary>
    public DotNetToolUpdateSettings Local() => WithArguments("--local");

    /// <summary>
    /// Adds <c>--tool-path</c>, the directory that contains the tool.
    /// </summary>
    /// <param name="directory">The directory.</param>
    public DotNetToolUpdateSettings ToolPath(string directory) => WithArguments("--tool-path", directory);

    /// <summary>
    /// Adds <c>--version</c>, the version to update the tool package to, such as <c>1.2.3</c>.
    /// </summary>
    /// <param name="version">The version.</param>
    public DotNetToolUpdateSettings Version(string version) => WithArguments("--version", version);

    /// <summary>
    /// Adds <c>--configfile</c>, the NuGet configuration file to use.
    /// </summary>
    /// <param name="file">The path of the NuGet configuration file.</param>
    public DotNetToolUpdateSettings ConfigFile(string file) => WithArguments("--configfile", file);

    /// <summary>
    /// Adds <c>--tool-manifest</c>, the local tool manifest to use.
    /// </summary>
    /// <param name="manifest">The path of the manifest file.</param>
    public DotNetToolUpdateSettings ToolManifest(string manifest) => WithArguments("--tool-manifest", manifest);

    /// <summary>
    /// Adds <c>--add-source</c>, a package source to use in addition to the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolUpdateSettings AddSource(string source) => WithArguments("--add-source", source);

    /// <summary>
    /// Adds <c>--source</c>, a package source to use instead of the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolUpdateSettings Source(string source) => WithArguments("--source", source);

    /// <summary>
    /// Adds <c>--framework</c>, the target framework to update the tool for, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetToolUpdateSettings Framework(string framework) => WithArguments("--framework", framework);

    /// <summary>
    /// Adds <c>--prerelease</c>, so prerelease packages are included.
    /// </summary>
    public DotNetToolUpdateSettings Prerelease() => WithArguments("--prerelease");

    /// <summary>
    /// Adds <c>--disable-parallel</c>, so projects aren't restored in parallel.
    /// </summary>
    public DotNetToolUpdateSettings DisableParallel() => WithArguments("--disable-parallel");

    /// <summary>
    /// Adds <c>--ignore-failed-sources</c>, so failing package sources are warnings instead of errors.
    /// </summary>
    public DotNetToolUpdateSettings IgnoreFailedSources() => WithArguments("--ignore-failed-sources");

    /// <summary>
    /// Adds <c>--no-http-cache</c>, so packages and HTTP requests aren't cached.
    /// </summary>
    public DotNetToolUpdateSettings NoHttpCache() => WithArguments("--no-http-cache");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetToolUpdateSettings Interactive() => WithArguments("--interactive");

    /// <summary>
    /// Adds <c>--verbosity</c>, which sets how much MSBuild writes.
    /// </summary>
    /// <param name="verbosity">The verbosity.</param>
    public DotNetToolUpdateSettings Verbosity(DotNetVerbosity verbosity) => WithArguments("--verbosity", verbosity.ToArgument());

    /// <summary>
    /// Adds <c>--allow-downgrade</c>, so the tool can be changed to a lower version.
    /// </summary>
    public DotNetToolUpdateSettings AllowDowngrade() => WithArguments("--allow-downgrade");

    /// <summary>
    /// Adds <c>--all</c>, so all tools are updated.
    /// </summary>
    public DotNetToolUpdateSettings All() => WithArguments("--all");
}

/// <summary>
/// The settings of <c>dotnet tool list</c>, run by <see cref="DotNet.ToolList(DotNetToolListSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolListSettings : ToolSettings<DotNetToolListSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool list</c>.
    /// </summary>
    public DotNetToolListSettings()
        : base(DotNet.FileName, "tool", "list")
    {
    }

    /// <summary>
    /// Adds the package of the tool to list instead of all tools.
    /// </summary>
    /// <param name="package">The package of the tool.</param>
    public DotNetToolListSettings Package(string package) => WithArguments(Required(package));

    /// <summary>
    /// Adds <c>--global</c>, so the tools installed for the current user are listed.
    /// </summary>
    public DotNetToolListSettings Global() => WithArguments("--global");

    /// <summary>
    /// Adds <c>--local</c>, so the tools of the local tool manifest are listed.
    /// </summary>
    public DotNetToolListSettings Local() => WithArguments("--local");

    /// <summary>
    /// Adds <c>--tool-path</c>, the directory that contains the tools.
    /// </summary>
    /// <param name="directory">The directory.</param>
    public DotNetToolListSettings ToolPath(string directory) => WithArguments("--tool-path", directory);

    /// <summary>
    /// Adds <c>--format</c>, the output format of the list.
    /// </summary>
    /// <param name="format">The output format.</param>
    public DotNetToolListSettings Format(DotNetToolListFormat format) => WithArguments("--format", format switch
    {
        DotNetToolListFormat.Table => "table",
        DotNetToolListFormat.Json => "json",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null),
    });
}

/// <summary>
/// The settings of <c>dotnet tool run</c>, run by <see cref="DotNet.ToolRun(DotNetToolRunSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolRunSettings : ToolSettings<DotNetToolRunSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool run</c>.
    /// </summary>
    /// <param name="command">The command name of the tool, such as <c>dotnet-ef</c>.</param>
    public DotNetToolRunSettings(string command)
        : base(DotNet.FileName, "tool", "run", Required(command))
    {
    }

    /// <summary>
    /// Adds <c>--allow-roll-forward</c>, so the tool can run on a newer .NET runtime if the one it targets isn't installed.
    /// </summary>
    public DotNetToolRunSettings AllowRollForward() => WithArguments("--allow-roll-forward");

    /// <summary>
    /// Adds <c>--</c> and <paramref name="arguments"/>, which are passed to the tool. Call it last, since every argument
    /// after it goes to the tool.
    /// </summary>
    /// <param name="arguments">The arguments of the tool.</param>
    public DotNetToolRunSettings ToolArguments(params string[] arguments) => WithArguments("--").WithArguments(arguments);
}

/// <summary>
/// The settings of <c>dotnet tool restore</c>, run by <see cref="DotNet.ToolRestore(DotNetToolRestoreSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolRestoreSettings : ToolSettings<DotNetToolRestoreSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool restore</c>.
    /// </summary>
    public DotNetToolRestoreSettings()
        : base(DotNet.FileName, "tool", "restore")
    {
    }

    /// <summary>
    /// Adds <c>--configfile</c>, the NuGet configuration file to use.
    /// </summary>
    /// <param name="file">The path of the NuGet configuration file.</param>
    public DotNetToolRestoreSettings ConfigFile(string file) => WithArguments("--configfile", file);

    /// <summary>
    /// Adds <c>--add-source</c>, a package source to use in addition to the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolRestoreSettings AddSource(string source) => WithArguments("--add-source", source);

    /// <summary>
    /// Adds <c>--tool-manifest</c>, the local tool manifest to restore.
    /// </summary>
    /// <param name="manifest">The path of the manifest file.</param>
    public DotNetToolRestoreSettings ToolManifest(string manifest) => WithArguments("--tool-manifest", manifest);

    /// <summary>
    /// Adds <c>--verbosity</c>, which sets how much MSBuild writes.
    /// </summary>
    /// <param name="verbosity">The verbosity.</param>
    public DotNetToolRestoreSettings Verbosity(DotNetVerbosity verbosity) => WithArguments("--verbosity", verbosity.ToArgument());

    /// <summary>
    /// Adds <c>--disable-parallel</c>, so projects aren't restored in parallel.
    /// </summary>
    public DotNetToolRestoreSettings DisableParallel() => WithArguments("--disable-parallel");

    /// <summary>
    /// Adds <c>--ignore-failed-sources</c>, so failing package sources are warnings instead of errors.
    /// </summary>
    public DotNetToolRestoreSettings IgnoreFailedSources() => WithArguments("--ignore-failed-sources");

    /// <summary>
    /// Adds <c>--no-http-cache</c>, so packages and HTTP requests aren't cached.
    /// </summary>
    public DotNetToolRestoreSettings NoHttpCache() => WithArguments("--no-http-cache");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetToolRestoreSettings Interactive() => WithArguments("--interactive");
}

/// <summary>
/// The settings of <c>dotnet tool search</c>, run by <see cref="DotNet.ToolSearch(DotNetToolSearchSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolSearchSettings : ToolSettings<DotNetToolSearchSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool search</c>.
    /// </summary>
    /// <param name="searchTerm">The text to search for in the package IDs and descriptions.</param>
    public DotNetToolSearchSettings(string searchTerm)
        : base(DotNet.FileName, "tool", "search", Required(searchTerm))
    {
    }

    /// <summary>
    /// Adds <c>--detail</c>, so the results show details.
    /// </summary>
    public DotNetToolSearchSettings Detail() => WithArguments("--detail");

    /// <summary>
    /// Adds <c>--skip</c>, the number of results to skip.
    /// </summary>
    /// <param name="count">The number of results.</param>
    public DotNetToolSearchSettings Skip(int count) => WithArguments("--skip", count.ToString(CultureInfo.InvariantCulture));

    /// <summary>
    /// Adds <c>--take</c>, the number of results to return.
    /// </summary>
    /// <param name="count">The number of results.</param>
    public DotNetToolSearchSettings Take(int count) => WithArguments("--take", count.ToString(CultureInfo.InvariantCulture));

    /// <summary>
    /// Adds <c>--prerelease</c>, so prerelease packages are included.
    /// </summary>
    public DotNetToolSearchSettings Prerelease() => WithArguments("--prerelease");
}

/// <summary>
/// The settings of <c>dotnet tool execute</c>, run by <see cref="DotNet.ToolExecute(DotNetToolExecuteSettings, CancellationToken)"/>.
/// </summary>
public sealed class DotNetToolExecuteSettings : ToolSettings<DotNetToolExecuteSettings>
{
    /// <summary>
    /// Creates settings of <c>dotnet tool execute</c>.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    public DotNetToolExecuteSettings(string package)
        : base(DotNet.FileName, "tool", "execute", Required(package))
    {
    }

    /// <summary>
    /// Adds <c>--version</c>, the version of the tool package, such as <c>1.2.3</c>.
    /// </summary>
    /// <param name="version">The version.</param>
    public DotNetToolExecuteSettings Version(string version) => WithArguments("--version", version);

    /// <summary>
    /// Adds <c>--allow-roll-forward</c>, so the tool can run on a newer .NET runtime if the one it targets isn't installed.
    /// </summary>
    public DotNetToolExecuteSettings AllowRollForward() => WithArguments("--allow-roll-forward");

    /// <summary>
    /// Adds <c>--prerelease</c>, so prerelease packages are included.
    /// </summary>
    public DotNetToolExecuteSettings Prerelease() => WithArguments("--prerelease");

    /// <summary>
    /// Adds <c>--configfile</c>, the NuGet configuration file to use.
    /// </summary>
    /// <param name="file">The path of the NuGet configuration file.</param>
    public DotNetToolExecuteSettings ConfigFile(string file) => WithArguments("--configfile", file);

    /// <summary>
    /// Adds <c>--source</c>, a package source to use instead of the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolExecuteSettings Source(string source) => WithArguments("--source", source);

    /// <summary>
    /// Adds <c>--add-source</c>, a package source to use in addition to the configured ones.
    /// </summary>
    /// <param name="source">The URL or path of the package source.</param>
    public DotNetToolExecuteSettings AddSource(string source) => WithArguments("--add-source", source);

    /// <summary>
    /// Adds <c>--verbosity</c>, which sets how much MSBuild writes.
    /// </summary>
    /// <param name="verbosity">The verbosity.</param>
    public DotNetToolExecuteSettings Verbosity(DotNetVerbosity verbosity) => WithArguments("--verbosity", verbosity.ToArgument());

    /// <summary>
    /// Adds <c>--disable-parallel</c>, so projects aren't restored in parallel.
    /// </summary>
    public DotNetToolExecuteSettings DisableParallel() => WithArguments("--disable-parallel");

    /// <summary>
    /// Adds <c>--ignore-failed-sources</c>, so failing package sources are warnings instead of errors.
    /// </summary>
    public DotNetToolExecuteSettings IgnoreFailedSources() => WithArguments("--ignore-failed-sources");

    /// <summary>
    /// Adds <c>--no-http-cache</c>, so packages and HTTP requests aren't cached.
    /// </summary>
    public DotNetToolExecuteSettings NoHttpCache() => WithArguments("--no-http-cache");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetToolExecuteSettings Interactive() => WithArguments("--interactive");

    /// <summary>
    /// Adds <c>--</c> and <paramref name="arguments"/>, which are passed to the tool. Call it last, since every argument
    /// after it goes to the tool.
    /// </summary>
    /// <param name="arguments">The arguments of the tool.</param>
    public DotNetToolExecuteSettings ToolArguments(params string[] arguments) => WithArguments("--").WithArguments(arguments);
}

internal static class DotNetArgument
{
    public static string Required(string value, [CallerArgumentExpression(nameof(value))] string? name = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(value, name);

        return value;
    }
}
