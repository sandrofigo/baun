namespace Baun.Tools.DotNet;

/// <summary>
/// Runs <c>dotnet</c> commands with typed settings, such as <see cref="Build(Func{DotNetBuildSettings, DotNetBuildSettings}?, CancellationToken)"/>,
/// <see cref="Test(Func{DotNetTestSettings, DotNetTestSettings}?, CancellationToken)"/> and
/// <see cref="Pack(Func{DotNetPackSettings, DotNetPackSettings}?, CancellationToken)"/>. The output is written with
/// <see cref="Logger"/>, which logs MSBuild errors and warnings as errors and warnings.
/// </summary>
/// <remarks>
/// Each command takes a lambda that configures its settings, or a settings object, and returns the result:
/// <code>
/// await DotNet.PackAsync(s => s.Solution(Solution).Configuration("Release").Output(ArtifactsDirectory).Version("1.2.3"));
/// </code>
/// The settings have methods for the options of the command, such as <c>Configuration("Release")</c>. Methods that start
/// with <c>With</c> are Baun's, such as <c>WithArguments</c> for any other argument and <c>WithAllowFailure</c>. For
/// other commands, use <see cref="Command(Func{ToolSettings, ToolSettings}, CancellationToken)"/>.
/// </remarks>
public static class DotNet
{
    /// <summary>
    /// The file name of the tool, <c>dotnet</c>.
    /// </summary>
    public const string FileName = "dotnet";

    private static ToolLogger logger = new DotNetLogger();

    /// <summary>
    /// Gets or sets the logger that writes the output of <c>dotnet</c>, unless the settings of a command set one with
    /// <c>WithLogger</c>. Defaults to a <see cref="DotNetLogger"/>. Set it to a class derived from
    /// <see cref="DotNetLogger"/> to change how the output of all <c>dotnet</c> commands is logged.
    /// </summary>
    public static ToolLogger Logger
    {
        get => logger;
        set => logger = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Runs <c>dotnet</c> with the arguments that <paramref name="configure"/> adds, such as
    /// <c>s => s.WithArguments("format", "--verify-no-changes")</c>, for commands without typed settings. Like
    /// <see cref="CommandAsync"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="CommandAsync"/>
    public static ToolResult Command(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default) =>
        Configure(configure).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet</c> with the arguments that <paramref name="configure"/> adds, such as
    /// <c>s => s.WithArguments("format", "--verify-no-changes")</c>, for commands without typed settings.
    /// </summary>
    /// <param name="configure">Configures the settings.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> CommandAsync(Func<ToolSettings, ToolSettings> configure, CancellationToken cancellationToken = default) =>
        Configure(configure).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet build</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="BuildAsync(Func{DotNetBuildSettings, DotNetBuildSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="BuildAsync(DotNetBuildSettings, CancellationToken)"/>
    public static ToolResult Build(Func<DotNetBuildSettings, DotNetBuildSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Build(Tool.Configure(new DotNetBuildSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet build</c> with <paramref name="settings"/>, like <see cref="BuildAsync(DotNetBuildSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="BuildAsync(DotNetBuildSettings, CancellationToken)"/>
    public static ToolResult Build(DotNetBuildSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet build</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="BuildAsync(DotNetBuildSettings, CancellationToken)"/>
    public static Task<ToolResult> BuildAsync(Func<DotNetBuildSettings, DotNetBuildSettings>? configure = null, CancellationToken cancellationToken = default) =>
        BuildAsync(Tool.Configure(new DotNetBuildSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet build</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> BuildAsync(DotNetBuildSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet test</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="TestAsync(Func{DotNetTestSettings, DotNetTestSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Solution(Solution).NoBuild()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="TestAsync(DotNetTestSettings, CancellationToken)"/>
    public static ToolResult Test(Func<DotNetTestSettings, DotNetTestSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Test(Tool.Configure(new DotNetTestSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet test</c> with <paramref name="settings"/>, like <see cref="TestAsync(DotNetTestSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="TestAsync(DotNetTestSettings, CancellationToken)"/>
    public static ToolResult Test(DotNetTestSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet test</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Solution(Solution).NoBuild()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="TestAsync(DotNetTestSettings, CancellationToken)"/>
    public static Task<ToolResult> TestAsync(Func<DotNetTestSettings, DotNetTestSettings>? configure = null, CancellationToken cancellationToken = default) =>
        TestAsync(Tool.Configure(new DotNetTestSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet test</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> TestAsync(DotNetTestSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet pack</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="PackAsync(Func{DotNetPackSettings, DotNetPackSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="PackAsync(DotNetPackSettings, CancellationToken)"/>
    public static ToolResult Pack(Func<DotNetPackSettings, DotNetPackSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Pack(Tool.Configure(new DotNetPackSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet pack</c> with <paramref name="settings"/>, like <see cref="PackAsync(DotNetPackSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="PackAsync(DotNetPackSettings, CancellationToken)"/>
    public static ToolResult Pack(DotNetPackSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet pack</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="PackAsync(DotNetPackSettings, CancellationToken)"/>
    public static Task<ToolResult> PackAsync(Func<DotNetPackSettings, DotNetPackSettings>? configure = null, CancellationToken cancellationToken = default) =>
        PackAsync(Tool.Configure(new DotNetPackSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet pack</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> PackAsync(DotNetPackSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet publish</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="PublishAsync(Func{DotNetPublishSettings, DotNetPublishSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="PublishAsync(DotNetPublishSettings, CancellationToken)"/>
    public static ToolResult Publish(Func<DotNetPublishSettings, DotNetPublishSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Publish(Tool.Configure(new DotNetPublishSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet publish</c> with <paramref name="settings"/>, like <see cref="PublishAsync(DotNetPublishSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="PublishAsync(DotNetPublishSettings, CancellationToken)"/>
    public static ToolResult Publish(DotNetPublishSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet publish</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="PublishAsync(DotNetPublishSettings, CancellationToken)"/>
    public static Task<ToolResult> PublishAsync(Func<DotNetPublishSettings, DotNetPublishSettings>? configure = null, CancellationToken cancellationToken = default) =>
        PublishAsync(Tool.Configure(new DotNetPublishSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet publish</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> PublishAsync(DotNetPublishSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet restore</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="RestoreAsync(Func{DotNetRestoreSettings, DotNetRestoreSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Solution(Solution)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="RestoreAsync(DotNetRestoreSettings, CancellationToken)"/>
    public static ToolResult Restore(Func<DotNetRestoreSettings, DotNetRestoreSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Restore(Tool.Configure(new DotNetRestoreSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet restore</c> with <paramref name="settings"/>, like <see cref="RestoreAsync(DotNetRestoreSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="RestoreAsync(DotNetRestoreSettings, CancellationToken)"/>
    public static ToolResult Restore(DotNetRestoreSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet restore</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Solution(Solution)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="RestoreAsync(DotNetRestoreSettings, CancellationToken)"/>
    public static Task<ToolResult> RestoreAsync(Func<DotNetRestoreSettings, DotNetRestoreSettings>? configure = null, CancellationToken cancellationToken = default) =>
        RestoreAsync(Tool.Configure(new DotNetRestoreSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet restore</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> RestoreAsync(DotNetRestoreSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet clean</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="CleanAsync(Func{DotNetCleanSettings, DotNetCleanSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="CleanAsync(DotNetCleanSettings, CancellationToken)"/>
    public static ToolResult Clean(Func<DotNetCleanSettings, DotNetCleanSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Clean(Tool.Configure(new DotNetCleanSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet clean</c> with <paramref name="settings"/>, like <see cref="CleanAsync(DotNetCleanSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="CleanAsync(DotNetCleanSettings, CancellationToken)"/>
    public static ToolResult Clean(DotNetCleanSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet clean</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Configuration("Release")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="CleanAsync(DotNetCleanSettings, CancellationToken)"/>
    public static Task<ToolResult> CleanAsync(Func<DotNetCleanSettings, DotNetCleanSettings>? configure = null, CancellationToken cancellationToken = default) =>
        CleanAsync(Tool.Configure(new DotNetCleanSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet clean</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> CleanAsync(DotNetCleanSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet run</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="RunAsync(Func{DotNetRunSettings, DotNetRunSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Project(project).ApplicationArguments("--help")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="RunAsync(DotNetRunSettings, CancellationToken)"/>
    public static ToolResult Run(Func<DotNetRunSettings, DotNetRunSettings>? configure = null, CancellationToken cancellationToken = default) =>
        Run(Tool.Configure(new DotNetRunSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet run</c> with <paramref name="settings"/>, like <see cref="RunAsync(DotNetRunSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="RunAsync(DotNetRunSettings, CancellationToken)"/>
    public static ToolResult Run(DotNetRunSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet run</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Project(project).ApplicationArguments("--help")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="RunAsync(DotNetRunSettings, CancellationToken)"/>
    public static Task<ToolResult> RunAsync(Func<DotNetRunSettings, DotNetRunSettings>? configure = null, CancellationToken cancellationToken = default) =>
        RunAsync(Tool.Configure(new DotNetRunSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet run</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> RunAsync(DotNetRunSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet nuget push</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="NuGetPushAsync(string, Func{DotNetNuGetPushSettings, DotNetNuGetPushSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="package">The package to push, or a pattern such as <c>artifacts/*.nupkg</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ApiKey(apiKey)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="NuGetPushAsync(DotNetNuGetPushSettings, CancellationToken)"/>
    public static ToolResult NuGetPush(string package, Func<DotNetNuGetPushSettings, DotNetNuGetPushSettings>? configure = null, CancellationToken cancellationToken = default) =>
        NuGetPush(Tool.Configure(new DotNetNuGetPushSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet nuget push</c> with <paramref name="settings"/>, like <see cref="NuGetPushAsync(DotNetNuGetPushSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="NuGetPushAsync(DotNetNuGetPushSettings, CancellationToken)"/>
    public static ToolResult NuGetPush(DotNetNuGetPushSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet nuget push</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="package">The package to push, or a pattern such as <c>artifacts/*.nupkg</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ApiKey(apiKey)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="NuGetPushAsync(DotNetNuGetPushSettings, CancellationToken)"/>
    public static Task<ToolResult> NuGetPushAsync(string package, Func<DotNetNuGetPushSettings, DotNetNuGetPushSettings>? configure = null, CancellationToken cancellationToken = default) =>
        NuGetPushAsync(Tool.Configure(new DotNetNuGetPushSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet nuget push</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> NuGetPushAsync(DotNetNuGetPushSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool install</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolInstallAsync(string, Func{DotNetToolInstallSettings, DotNetToolInstallSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolInstallAsync(DotNetToolInstallSettings, CancellationToken)"/>
    public static ToolResult ToolInstall(string package, Func<DotNetToolInstallSettings, DotNetToolInstallSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolInstall(Tool.Configure(new DotNetToolInstallSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool install</c> with <paramref name="settings"/>, like <see cref="ToolInstallAsync(DotNetToolInstallSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolInstallAsync(DotNetToolInstallSettings, CancellationToken)"/>
    public static ToolResult ToolInstall(DotNetToolInstallSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool install</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolInstallAsync(DotNetToolInstallSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolInstallAsync(string package, Func<DotNetToolInstallSettings, DotNetToolInstallSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolInstallAsync(Tool.Configure(new DotNetToolInstallSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool install</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolInstallAsync(DotNetToolInstallSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool uninstall</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolUninstallAsync(string, Func{DotNetToolUninstallSettings, DotNetToolUninstallSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="package">The package of the tool.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolUninstallAsync(DotNetToolUninstallSettings, CancellationToken)"/>
    public static ToolResult ToolUninstall(string package, Func<DotNetToolUninstallSettings, DotNetToolUninstallSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolUninstall(Tool.Configure(new DotNetToolUninstallSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool uninstall</c> with <paramref name="settings"/>, like <see cref="ToolUninstallAsync(DotNetToolUninstallSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolUninstallAsync(DotNetToolUninstallSettings, CancellationToken)"/>
    public static ToolResult ToolUninstall(DotNetToolUninstallSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool uninstall</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="package">The package of the tool.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolUninstallAsync(DotNetToolUninstallSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolUninstallAsync(string package, Func<DotNetToolUninstallSettings, DotNetToolUninstallSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolUninstallAsync(Tool.Configure(new DotNetToolUninstallSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool uninstall</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolUninstallAsync(DotNetToolUninstallSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool update</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolUpdateAsync(Func{DotNetToolUpdateSettings, DotNetToolUpdateSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.All()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolUpdateAsync(DotNetToolUpdateSettings, CancellationToken)"/>
    public static ToolResult ToolUpdate(Func<DotNetToolUpdateSettings, DotNetToolUpdateSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolUpdate(Tool.Configure(new DotNetToolUpdateSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool update</c> with <paramref name="settings"/>, like <see cref="ToolUpdateAsync(DotNetToolUpdateSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolUpdateAsync(DotNetToolUpdateSettings, CancellationToken)"/>
    public static ToolResult ToolUpdate(DotNetToolUpdateSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool update</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.All()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolUpdateAsync(DotNetToolUpdateSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolUpdateAsync(Func<DotNetToolUpdateSettings, DotNetToolUpdateSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolUpdateAsync(Tool.Configure(new DotNetToolUpdateSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool update</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolUpdateAsync(DotNetToolUpdateSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool list</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolListAsync(Func{DotNetToolListSettings, DotNetToolListSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolListAsync(DotNetToolListSettings, CancellationToken)"/>
    public static ToolResult ToolList(Func<DotNetToolListSettings, DotNetToolListSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolList(Tool.Configure(new DotNetToolListSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool list</c> with <paramref name="settings"/>, like <see cref="ToolListAsync(DotNetToolListSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolListAsync(DotNetToolListSettings, CancellationToken)"/>
    public static ToolResult ToolList(DotNetToolListSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool list</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.Global()</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolListAsync(DotNetToolListSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolListAsync(Func<DotNetToolListSettings, DotNetToolListSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolListAsync(Tool.Configure(new DotNetToolListSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool list</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolListAsync(DotNetToolListSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool run</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolRunAsync(string, Func{DotNetToolRunSettings, DotNetToolRunSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="command">The command name of the tool, such as <c>dotnet-ef</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolArguments("database", "update")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolRunAsync(DotNetToolRunSettings, CancellationToken)"/>
    public static ToolResult ToolRun(string command, Func<DotNetToolRunSettings, DotNetToolRunSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolRun(Tool.Configure(new DotNetToolRunSettings(command), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool run</c> with <paramref name="settings"/>, like <see cref="ToolRunAsync(DotNetToolRunSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolRunAsync(DotNetToolRunSettings, CancellationToken)"/>
    public static ToolResult ToolRun(DotNetToolRunSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool run</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="command">The command name of the tool, such as <c>dotnet-ef</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolArguments("database", "update")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolRunAsync(DotNetToolRunSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolRunAsync(string command, Func<DotNetToolRunSettings, DotNetToolRunSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolRunAsync(Tool.Configure(new DotNetToolRunSettings(command), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool run</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolRunAsync(DotNetToolRunSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool restore</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolRestoreAsync(Func{DotNetToolRestoreSettings, DotNetToolRestoreSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolManifest(manifest)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolRestoreAsync(DotNetToolRestoreSettings, CancellationToken)"/>
    public static ToolResult ToolRestore(Func<DotNetToolRestoreSettings, DotNetToolRestoreSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolRestore(Tool.Configure(new DotNetToolRestoreSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool restore</c> with <paramref name="settings"/>, like <see cref="ToolRestoreAsync(DotNetToolRestoreSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolRestoreAsync(DotNetToolRestoreSettings, CancellationToken)"/>
    public static ToolResult ToolRestore(DotNetToolRestoreSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool restore</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolManifest(manifest)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolRestoreAsync(DotNetToolRestoreSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolRestoreAsync(Func<DotNetToolRestoreSettings, DotNetToolRestoreSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolRestoreAsync(Tool.Configure(new DotNetToolRestoreSettings(), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool restore</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolRestoreAsync(DotNetToolRestoreSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool search</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolSearchAsync(string, Func{DotNetToolSearchSettings, DotNetToolSearchSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="searchTerm">The text to search for in the package IDs and descriptions.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Take(10)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolSearchAsync(DotNetToolSearchSettings, CancellationToken)"/>
    public static ToolResult ToolSearch(string searchTerm, Func<DotNetToolSearchSettings, DotNetToolSearchSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolSearch(Tool.Configure(new DotNetToolSearchSettings(searchTerm), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool search</c> with <paramref name="settings"/>, like <see cref="ToolSearchAsync(DotNetToolSearchSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolSearchAsync(DotNetToolSearchSettings, CancellationToken)"/>
    public static ToolResult ToolSearch(DotNetToolSearchSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool search</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="searchTerm">The text to search for in the package IDs and descriptions.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.Take(10)</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolSearchAsync(DotNetToolSearchSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolSearchAsync(string searchTerm, Func<DotNetToolSearchSettings, DotNetToolSearchSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolSearchAsync(Tool.Configure(new DotNetToolSearchSettings(searchTerm), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool search</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolSearchAsync(DotNetToolSearchSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool execute</c> with the settings that <paramref name="configure"/> returns, like
    /// <see cref="ToolExecuteAsync(string, Func{DotNetToolExecuteSettings, DotNetToolExecuteSettings}?, CancellationToken)"/>, but waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolArguments("--help")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolExecuteAsync(DotNetToolExecuteSettings, CancellationToken)"/>
    public static ToolResult ToolExecute(string package, Func<DotNetToolExecuteSettings, DotNetToolExecuteSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolExecute(Tool.Configure(new DotNetToolExecuteSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool execute</c> with <paramref name="settings"/>, like <see cref="ToolExecuteAsync(DotNetToolExecuteSettings, CancellationToken)"/>, but
    /// waits for <c>dotnet</c> to exit.
    /// </summary>
    /// <inheritdoc cref="ToolExecuteAsync(DotNetToolExecuteSettings, CancellationToken)"/>
    public static ToolResult ToolExecute(DotNetToolExecuteSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool execute</c> with the settings that <paramref name="configure"/> returns.
    /// </summary>
    /// <param name="package">The package of the tool, such as <c>dotnetsay</c> or <c>dotnetsay@3.0.3</c>.</param>
    /// <param name="configure">Configures the settings, such as <c>s => s.ToolArguments("--help")</c>, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <inheritdoc cref="ToolExecuteAsync(DotNetToolExecuteSettings, CancellationToken)"/>
    public static Task<ToolResult> ToolExecuteAsync(string package, Func<DotNetToolExecuteSettings, DotNetToolExecuteSettings>? configure = null, CancellationToken cancellationToken = default) =>
        ToolExecuteAsync(Tool.Configure(new DotNetToolExecuteSettings(package), configure), cancellationToken);

    /// <summary>
    /// Runs <c>dotnet tool execute</c> with <paramref name="settings"/>.
    /// </summary>
    /// <param name="settings">The settings of the command.</param>
    /// <param name="cancellationToken">Stops <c>dotnet</c> and the processes it started when canceled.</param>
    /// <returns>The exit code and output of <c>dotnet</c>. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException"><c>dotnet</c> exited with a code other than 0, and failure isn't allowed.</exception>
    public static Task<ToolResult> ToolExecuteAsync(DotNetToolExecuteSettings settings, CancellationToken cancellationToken = default) =>
        Settings(settings).RunAsync(Logger, cancellationToken);

    private static ToolInvocation Configure(Func<ToolSettings, ToolSettings> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        return Tool.Configure(new ToolSettings(FileName), configure).Invocation;
    }

    private static ToolInvocation Settings<TSettings>(TSettings settings)
        where TSettings : ToolSettings<TSettings>
    {
        ArgumentNullException.ThrowIfNull(settings);

        return settings.Invocation;
    }
}
