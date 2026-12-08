namespace Baun.Tools.DotNet;

/// <summary>
/// A <c>dotnet build</c> command, which <see cref="DotNet.Build"/> creates.
/// </summary>
public sealed class DotNetBuildCommand : DotNetMSBuildCommand<DotNetBuildCommand>
{
    internal DotNetBuildCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetBuildCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetBuildCommand Framework(string framework) => Arguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory to put the built files in.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetBuildCommand Output(string directory) => Arguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetBuildCommand NoRestore() => Arguments("--no-restore");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>, whether to include the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetBuildCommand SelfContained(bool selfContained = true) =>
        Arguments(selfContained ? "--self-contained" : "--no-self-contained");

    /// <inheritdoc/>
    protected override DotNetBuildCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet test</c> command, which <see cref="DotNet.Test"/> creates.
/// </summary>
public sealed class DotNetTestCommand : DotNetMSBuildCommand<DotNetTestCommand>
{
    internal DotNetTestCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--solution</c>, the solution to test with Microsoft.Testing.Platform.
    /// </summary>
    /// <param name="solution">The path of the solution.</param>
    public DotNetTestCommand Solution(string solution) => Arguments("--solution", solution);

    /// <summary>
    /// Adds <c>--project</c>, the project to test with Microsoft.Testing.Platform.
    /// </summary>
    /// <param name="project">The path of the project.</param>
    public DotNetTestCommand Project(string project) => Arguments("--project", project);

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetTestCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetTestCommand Framework(string framework) => Arguments("--framework", framework);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetTestCommand NoRestore() => Arguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the tests run without building first.
    /// </summary>
    public DotNetTestCommand NoBuild() => Arguments("--no-build");

    /// <inheritdoc/>
    protected override DotNetTestCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet pack</c> command, which <see cref="DotNet.Pack"/> creates.
/// </summary>
public sealed class DotNetPackCommand : DotNetMSBuildCommand<DotNetPackCommand>
{
    internal DotNetPackCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetPackCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--output</c>, the directory to put the packages in.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetPackCommand Output(string directory) => Arguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetPackCommand NoRestore() => Arguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the packages are created without building first.
    /// </summary>
    public DotNetPackCommand NoBuild() => Arguments("--no-build");

    /// <inheritdoc/>
    protected override DotNetPackCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet publish</c> command, which <see cref="DotNet.Publish"/> creates.
/// </summary>
public sealed class DotNetPublishCommand : DotNetMSBuildCommand<DotNetPublishCommand>
{
    internal DotNetPublishCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetPublishCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetPublishCommand Framework(string framework) => Arguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory to publish to.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetPublishCommand Output(string directory) => Arguments("--output", directory);

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetPublishCommand NoRestore() => Arguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-build</c>, so the files are published without building first.
    /// </summary>
    public DotNetPublishCommand NoBuild() => Arguments("--no-build");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>, whether to publish the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetPublishCommand SelfContained(bool selfContained = true) =>
        Arguments(selfContained ? "--self-contained" : "--no-self-contained");

    /// <inheritdoc/>
    protected override DotNetPublishCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet restore</c> command, which <see cref="DotNet.Restore"/> creates.
/// </summary>
public sealed class DotNetRestoreCommand : DotNetMSBuildCommand<DotNetRestoreCommand>
{
    internal DotNetRestoreCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <inheritdoc/>
    protected override DotNetRestoreCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet clean</c> command, which <see cref="DotNet.Clean"/> creates.
/// </summary>
public sealed class DotNetCleanCommand : DotNetMSBuildCommand<DotNetCleanCommand>
{
    internal DotNetCleanCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The configuration to clean.</param>
    public DotNetCleanCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework to clean.</param>
    public DotNetCleanCommand Framework(string framework) => Arguments("--framework", framework);

    /// <summary>
    /// Adds <c>--output</c>, the directory with the built files to clean.
    /// </summary>
    /// <param name="directory">The output directory.</param>
    public DotNetCleanCommand Output(string directory) => Arguments("--output", directory);

    /// <inheritdoc/>
    protected override DotNetCleanCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet run</c> command, which <see cref="DotNet.Run"/> creates.
/// </summary>
public sealed class DotNetRunCommand : DotNetMSBuildCommand<DotNetRunCommand>
{
    internal DotNetRunCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--configuration</c>, such as <c>Release</c>.
    /// </summary>
    /// <param name="configuration">The build configuration.</param>
    public DotNetRunCommand Configuration(string configuration) => Arguments("--configuration", configuration);

    /// <summary>
    /// Adds <c>--project</c>, the project to run, or the directory that contains it.
    /// </summary>
    /// <param name="project">The path of the project or its directory.</param>
    public DotNetRunCommand Project(string project) => Arguments("--project", project);

    /// <summary>
    /// Adds <c>--framework</c>, such as <c>net10.0</c>.
    /// </summary>
    /// <param name="framework">The target framework.</param>
    public DotNetRunCommand Framework(string framework) => Arguments("--framework", framework);

    /// <summary>
    /// Adds <c>--file</c>, the file-based app to run, such as <c>app.cs</c>.
    /// </summary>
    /// <param name="file">The path of the file.</param>
    public DotNetRunCommand File(string file) => Arguments("--file", file);

    /// <summary>
    /// Adds <c>--launch-profile</c>, the launch profile to run with.
    /// </summary>
    /// <param name="launchProfile">The name of the launch profile.</param>
    public DotNetRunCommand LaunchProfile(string launchProfile) => Arguments("--launch-profile", launchProfile);

    /// <summary>
    /// Adds <c>--no-launch-profile</c>, so the app runs without a launch profile.
    /// </summary>
    public DotNetRunCommand NoLaunchProfile() => Arguments("--no-launch-profile");

    /// <summary>
    /// Adds <c>--device</c>, the device to run the app on.
    /// </summary>
    /// <param name="device">The identifier of the device.</param>
    public DotNetRunCommand Device(string device) => Arguments("--device", device);

    /// <summary>
    /// Adds <c>--list-devices</c>, so the command lists the devices the app can run on instead of running it.
    /// </summary>
    public DotNetRunCommand ListDevices() => Arguments("--list-devices");

    /// <summary>
    /// Adds <c>--no-build</c>, so the app runs without building first.
    /// </summary>
    public DotNetRunCommand NoBuild() => Arguments("--no-build");

    /// <summary>
    /// Adds <c>--interactive</c>, so the command can wait for user input, such as to authenticate.
    /// </summary>
    public DotNetRunCommand Interactive() => Arguments("--interactive");

    /// <summary>
    /// Adds <c>--no-restore</c>, so the command doesn't restore packages first.
    /// </summary>
    public DotNetRunCommand NoRestore() => Arguments("--no-restore");

    /// <summary>
    /// Adds <c>--no-cache</c>, so the app is always built before it runs, even when it's up to date.
    /// </summary>
    public DotNetRunCommand NoCache() => Arguments("--no-cache");

    /// <summary>
    /// Adds <c>--self-contained</c> or <c>--no-self-contained</c>, whether to include the .NET runtime with the app.
    /// </summary>
    /// <param name="selfContained">Whether the app is self-contained.</param>
    public DotNetRunCommand SelfContained(bool selfContained = true) =>
        Arguments(selfContained ? "--self-contained" : "--no-self-contained");

    /// <summary>
    /// Adds <c>--arch</c>, the target architecture, such as <c>x64</c>.
    /// </summary>
    /// <param name="architecture">The target architecture.</param>
    public DotNetRunCommand Arch(string architecture) => Arguments("--arch", architecture);

    /// <summary>
    /// Adds <c>--os</c>, the target operating system, such as <c>linux</c>.
    /// </summary>
    /// <param name="os">The target operating system.</param>
    public DotNetRunCommand Os(string os) => Arguments("--os", os);

    /// <summary>
    /// Adds <c>--disable-build-servers</c>, so the build doesn't use persistent build servers.
    /// </summary>
    public DotNetRunCommand DisableBuildServers() => Arguments("--disable-build-servers");

    /// <summary>
    /// Adds <c>--artifacts-path</c>, the directory to put all output of the project in.
    /// </summary>
    /// <param name="directory">The artifacts directory.</param>
    public DotNetRunCommand ArtifactsPath(string directory) => Arguments("--artifacts-path", directory);

    /// <summary>
    /// Adds <c>--environment name=value</c>, which sets an environment variable of the app.
    /// </summary>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value of the environment variable.</param>
    public DotNetRunCommand Environment(string name, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        return Arguments("--environment", $"{name}={value}");
    }

    /// <summary>
    /// Adds <c>--</c> and <paramref name="arguments"/>, which are passed to the app. Call it last, since every argument
    /// after it goes to the app.
    /// </summary>
    /// <param name="arguments">The arguments of the app.</param>
    public DotNetRunCommand ApplicationArguments(params string[] arguments) => Arguments("--").Arguments(arguments);

    /// <inheritdoc/>
    protected override DotNetRunCommand With(ToolCommand command) => new(command);
}

/// <summary>
/// A <c>dotnet nuget push</c> command, which <see cref="DotNet.NuGetPush"/> creates.
/// </summary>
public sealed class DotNetNuGetPushCommand : ToolCommand<DotNetNuGetPushCommand>
{
    internal DotNetNuGetPushCommand(ToolCommand command)
        : base(command)
    {
    }

    /// <summary>
    /// Adds <c>--api-key</c> with <paramref name="apiKey"/> as a secret, so it's logged as <c>***</c>.
    /// </summary>
    /// <param name="apiKey">The API key of the package source.</param>
    public DotNetNuGetPushCommand ApiKey(string apiKey) => Arguments("--api-key").Secret(apiKey);

    /// <summary>
    /// Adds <c>--source</c>, the package source to push to, such as <c>https://api.nuget.org/v3/index.json</c>.
    /// </summary>
    /// <param name="source">The URL or name of the package source.</param>
    public DotNetNuGetPushCommand Source(string source) => Arguments("--source", source);

    /// <summary>
    /// Adds <c>--skip-duplicate</c>, so a package whose version already exists is skipped instead of failing the push.
    /// </summary>
    public DotNetNuGetPushCommand SkipDuplicate() => Arguments("--skip-duplicate");

    /// <inheritdoc/>
    protected override DotNetNuGetPushCommand With(ToolCommand command) => new(command);
}
