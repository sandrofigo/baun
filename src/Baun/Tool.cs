using Baun.Logging;

namespace Baun;

/// <summary>
/// Runs command-line tools, such as <c>gh</c>, and writes their output to the log. Tools with typed settings, such as
/// <c>DotNet</c> and <c>Git</c>, have their own class.
/// </summary>
/// <remarks>
/// <para>
/// Each run first logs the command as <see cref="LogLevel.Information"/>, such as <c>› gh release view</c>. Arguments
/// added with <see cref="ToolSettings{TSelf}.WithSecret"/> are logged as <c>***</c>, including in the tool's output.
/// </para>
/// <para>
/// Each line the tool writes goes to a <see cref="ToolLogger"/>, which picks its level. The default one, <see cref="Logger"/>,
/// logs each line of the standard output as <see cref="LogLevel.Debug"/>, and each line of the standard error as
/// <see cref="LogLevel.Warning"/>, since many tools write progress there. The lines are logged as they are, so braces
/// in them don't count as message template properties.
/// </para>
/// </remarks>
public static class Tool
{
    private static ToolLogger logger = ToolLogger.Default;

    /// <summary>
    /// Gets or sets the logger that writes the output of the tools that <see cref="Run(string, Func{ToolSettings, ToolSettings}?, CancellationToken)"/>
    /// runs, unless their settings set one with <see cref="ToolSettings{TSelf}.WithLogger"/>. Defaults to
    /// <see cref="ToolLogger.Default"/>.
    /// </summary>
    public static ToolLogger Logger
    {
        get => logger;
        set => logger = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Runs <paramref name="fileName"/> with the settings that <paramref name="configure"/> returns, and throws if it
    /// fails. Like <see cref="RunAsync(string, Func{ToolSettings, ToolSettings}?, CancellationToken)"/>, but waits for
    /// the tool to exit.
    /// </summary>
    /// <inheritdoc cref="RunAsync(string, Func{ToolSettings, ToolSettings}?, CancellationToken)"/>
    public static ToolResult Run(
        string fileName,
        Func<ToolSettings, ToolSettings>? configure = null,
        CancellationToken cancellationToken = default) =>
        Run(Configure(new ToolSettings(fileName), configure), cancellationToken);

    /// <summary>
    /// Runs the tool of <paramref name="settings"/>, and throws if it fails. Like
    /// <see cref="RunAsync{TSettings}(TSettings, CancellationToken)"/>, but waits for the tool to exit.
    /// </summary>
    /// <inheritdoc cref="RunAsync{TSettings}(TSettings, CancellationToken)"/>
    public static ToolResult Run<TSettings>(TSettings settings, CancellationToken cancellationToken = default)
        where TSettings : ToolSettings<TSettings> =>
        Configure(settings, configure: null).Invocation.Run(Logger, cancellationToken);

    /// <summary>
    /// Runs <paramref name="fileName"/> with the settings that <paramref name="configure"/> returns, and throws if it
    /// fails, unless they allow it with <see cref="ToolSettings{TSelf}.WithAllowFailure"/>.
    /// </summary>
    /// <param name="fileName">The tool to run, such as <c>gh</c>. It's searched in the <c>PATH</c>.</param>
    /// <param name="configure">
    /// Configures the settings, such as <c>s => s.WithArguments("release", "view")</c>, or <see langword="null"/> to run
    /// the tool without arguments.
    /// </param>
    /// <param name="cancellationToken">Stops the tool and the processes it started when canceled.</param>
    /// <returns>The exit code and output of the tool. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException">The tool exited with a code other than 0, and failure isn't allowed.</exception>
    /// <exception cref="InvalidOperationException">
    /// The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.
    /// </exception>
    public static Task<ToolResult> RunAsync(
        string fileName,
        Func<ToolSettings, ToolSettings>? configure = null,
        CancellationToken cancellationToken = default) =>
        RunAsync(Configure(new ToolSettings(fileName), configure), cancellationToken);

    /// <summary>
    /// Runs the tool of <paramref name="settings"/>, and throws if it fails, unless they allow it with
    /// <see cref="ToolSettings{TSelf}.WithAllowFailure"/>. It also runs the typed settings of other tools, which derive
    /// from <see cref="ToolSettings{TSelf}"/>.
    /// </summary>
    /// <typeparam name="TSettings">The type of the settings, such as <see cref="ToolSettings"/>.</typeparam>
    /// <param name="settings">The tool, its arguments and how to run it.</param>
    /// <param name="cancellationToken">Stops the tool and the processes it started when canceled.</param>
    /// <returns>The exit code and output of the tool. The output isn't masked, so it includes secrets.</returns>
    /// <exception cref="ToolException">The tool exited with a code other than 0, and failure isn't allowed.</exception>
    /// <exception cref="InvalidOperationException">
    /// The tool couldn't be started, for example because it isn't installed or the working directory doesn't exist.
    /// </exception>
    public static Task<ToolResult> RunAsync<TSettings>(TSettings settings, CancellationToken cancellationToken = default)
        where TSettings : ToolSettings<TSettings> =>
        Configure(settings, configure: null).Invocation.RunAsync(Logger, cancellationToken);

    /// <summary>
    /// Returns <paramref name="settings"/> changed by <paramref name="configure"/>, for the methods of a tool that take a
    /// lambda.
    /// </summary>
    internal static TSettings Configure<TSettings>(TSettings settings, Func<TSettings, TSettings>? configure)
        where TSettings : ToolSettings<TSettings>
    {
        ArgumentNullException.ThrowIfNull(settings);

        return configure is null
            ? settings
            : configure(settings) ?? throw new InvalidOperationException("The lambda that configures the settings returned null.");
    }
}
