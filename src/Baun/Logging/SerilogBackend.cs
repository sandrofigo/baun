using Serilog;
using Serilog.Events;

namespace Baun.Logging;

/// <summary>
/// Writes the messages of <see cref="Log"/> with Serilog.
/// </summary>
internal sealed class SerilogBackend(ILogger logger) : ILogBackend, IDisposable
{
    /// <summary>
    /// Creates a backend that writes messages of <paramref name="minimumLevel"/> and above to <paramref name="console"/>.
    /// Dispose it to flush the logger.
    /// </summary>
    /// <param name="console">The console to write to.</param>
    /// <param name="minimumLevel">The lowest level that is written.</param>
    /// <param name="recap">Collects the warnings and errors that are written, if set.</param>
    /// <param name="logging">The output template and Serilog changes of the build, if set.</param>
    public static SerilogBackend ForConsole(
        Spectre.Console.IAnsiConsole console,
        LogLevel minimumLevel,
        LogRecap? recap = null,
        LoggingConfiguration? logging = null)
    {
        LoggerConfiguration configuration = new LoggerConfiguration()
            .MinimumLevel.Is(ToSerilog(minimumLevel))
            .Destructure.AsScalar<CommandLine>()
            .WriteTo.Sink(new AnsiConsoleSink(console, logging?.Template));

        if (recap is not null)
        {
            configuration = configuration.WriteTo.Sink(recap, LogEventLevel.Warning);
        }

        foreach (Action<LoggerConfiguration> configure in logging?.SerilogConfigurations ?? [])
        {
            configure(configuration);
        }

        return new SerilogBackend(configuration.CreateLogger());
    }

    public bool IsEnabled(LogLevel level) => logger.IsEnabled(ToSerilog(level));

    public void Write(LogLevel level, Exception? exception, string messageTemplate, object?[] propertyValues) =>
        logger.Write(ToSerilog(level), exception, messageTemplate, propertyValues);

    public void Dispose() => (logger as IDisposable)?.Dispose();

    internal static LogEventLevel ToSerilog(LogLevel level) => level switch
    {
        LogLevel.Verbose => LogEventLevel.Verbose,
        LogLevel.Debug => LogEventLevel.Debug,
        LogLevel.Information => LogEventLevel.Information,
        LogLevel.Warning => LogEventLevel.Warning,
        LogLevel.Error => LogEventLevel.Error,
        LogLevel.Fatal => LogEventLevel.Fatal,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, null),
    };
}
