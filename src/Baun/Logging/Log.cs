namespace Baun.Logging;

/// <summary>
/// Writes log messages, each on a line that starts with the time and the level, such as <c>14:03:52 INF Restoring</c>.
/// </summary>
/// <remarks>
/// <para>
/// Messages are message templates: name the values in braces and pass them in the same order, such as
/// <c>Log.Information("Built {Project} in {Configuration}", project.Name, Configuration)</c>. The values are
/// highlighted in the output. Use <c>{{</c> and <c>}}</c> for literal braces.
/// </para>
/// <para>
/// Builds write messages of <see cref="LogLevel.Debug"/> and above. Pass <c>--verbosity &lt;level&gt;</c> or set
/// <c>BAUN_VERBOSITY</c> to change that, such as <c>--verbosity information</c> to hide the output of tools.
/// </para>
/// </remarks>
public static class Log
{
    private static readonly Lazy<ILogBackend> defaultBackend =
        new(() => SerilogBackend.ForConsole(BaunConsole.Create(), DefaultLevel));

    /// <summary>
    /// The lowest level a build writes when no verbosity is set.
    /// </summary>
    internal const LogLevel DefaultLevel = LogLevel.Debug;

    /// <summary>
    /// The backend of the build that runs in the current asynchronous flow. It's tracked per flow so that builds
    /// running in parallel, such as in tests, each write to their own console.
    /// </summary>
    private static readonly AsyncLocal<ILogBackend?> current = new();

    private static ILogBackend Backend => current.Value ?? defaultBackend.Value;

    /// <summary>
    /// Returns whether messages of <paramref name="level"/> are written.
    /// </summary>
    public static bool IsEnabled(LogLevel level) => Backend.IsEnabled(level);

    /// <summary>
    /// Writes a <see cref="LogLevel.Verbose"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Verbose(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Verbose, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Verbose"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Verbose(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Verbose, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Debug"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Debug(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Debug, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Debug"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Debug(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Debug, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Information"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Information(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Information, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Information"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Information(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Information, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Warning"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Warning(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Warning, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Warning"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Warning(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Warning, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Error"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Error(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Error, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Error"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Error(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Error, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Fatal"/> message.
    /// </summary>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Fatal(string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Fatal, null, messageTemplate, propertyValues);

    /// <summary>
    /// Writes a <see cref="LogLevel.Fatal"/> message followed by an exception.
    /// </summary>
    /// <param name="exception">The exception to write after the message.</param>
    /// <param name="messageTemplate">The message, with the names of its values in braces.</param>
    /// <param name="propertyValues">The values of the names in the message, in order.</param>
    [MessageTemplateFormatMethod("messageTemplate")]
    public static void Fatal(Exception? exception, string messageTemplate, params object?[] propertyValues) =>
        Write(LogLevel.Fatal, exception, messageTemplate, propertyValues);

    /// <summary>
    /// Writes <paramref name="text"/> as it is, without reading it as a message template.
    /// </summary>
    internal static void WriteText(LogLevel level, string text) =>
        Write(level, null, text.Replace("{", "{{").Replace("}", "}}"), []);

    /// <summary>
    /// Writes <paramref name="commandLine"/>, a command being run, as an <see cref="LogLevel.Information"/> message,
    /// such as <c>› dotnet test</c>.
    /// </summary>
    internal static void WriteCommand(string commandLine) =>
        Write(LogLevel.Information, null, "{Command}", [new CommandLine(commandLine)]);

    /// <summary>
    /// Writes the messages of the current asynchronous flow to <paramref name="backend"/> until the returned scope is
    /// disposed.
    /// </summary>
    internal static IDisposable Use(ILogBackend backend)
    {
        ILogBackend? previous = current.Value;
        current.Value = backend;
        return new Scope(() => current.Value = previous);
    }

    private static void Write(LogLevel level, Exception? exception, string messageTemplate, object?[]? propertyValues)
    {
        ArgumentNullException.ThrowIfNull(messageTemplate);

        ILogBackend backend = Backend;

        if (backend.IsEnabled(level))
        {
            // A single null argument arrives as a null array, such as Log.Information("{Value}", null).
            backend.Write(level, exception, messageTemplate, propertyValues ?? [null]);
        }
    }

    private sealed class Scope(Action end) : IDisposable
    {
        private bool disposed;

        public void Dispose()
        {
            if (!disposed)
            {
                disposed = true;
                end();
            }
        }
    }
}
