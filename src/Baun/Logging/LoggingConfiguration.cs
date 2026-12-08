using System.Globalization;
using Serilog;
using Serilog.Events;
using Serilog.Parsing;

namespace Baun.Logging;

/// <summary>
/// How a build writes log messages and step headings. Change it with <see cref="BaunConfiguration.Logging"/>.
/// </summary>
public sealed class LoggingConfiguration
{
    /// <summary>
    /// The default template of each log line, which writes lines such as <c>14:03:52 INF Building App</c>.
    /// <see cref="OutputTemplate"/> replaces it. To add to the line, build on it, such as
    /// <c>"{MachineName} " + LoggingConfiguration.DefaultOutputTemplate</c>.
    /// </summary>
    public const string DefaultOutputTemplate = "{Timestamp:HH:mm:ss} {Level:u3} {Message}";

    private static readonly MessageTemplateParser parser = new();

    private readonly List<Action<LoggerConfiguration>> serilog = [];

    internal LogLevel Level { get; private set; } = Log.DefaultLevel;

    internal MessageTemplate Template { get; private set; } = parser.Parse(DefaultOutputTemplate);

    internal Action<StepHeaderContext> Header { get; private set; } = StepHeaders.Box;

    internal Action<BuildSummaryContext> SummaryWriter { get; private set; } = Summaries.Table;

    internal Action<BuildSummaryContext> ResultLineWriter { get; private set; } = Summaries.ResultLine;

    internal IReadOnlyList<Action<LoggerConfiguration>> SerilogConfigurations => serilog;

    /// <summary>
    /// Sets the lowest level that is written when neither <c>--verbosity</c> nor <c>BAUN_VERBOSITY</c> sets one. Defaults
    /// to <see cref="LogLevel.Debug"/>.
    /// </summary>
    /// <param name="level">The lowest level to write.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public LoggingConfiguration MinimumLevel(LogLevel level)
    {
        if (!Enum.IsDefined(level))
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, null);
        }

        Level = level;
        return this;
    }

    /// <summary>
    /// Sets the template of each log line. Defaults to <see cref="DefaultOutputTemplate"/>.
    /// </summary>
    /// <remarks>
    /// The template is plain text with values in braces: <c>{Timestamp}</c> with a format such as <c>{Timestamp:HH:mm:ss}</c>,
    /// <c>{Level}</c> with the format <c>u3</c>, <c>w3</c>, <c>u</c> or <c>w</c> for three letters or the whole name in
    /// upper or lower case, <c>{Message}</c>, and any other property of the message, such as one a Serilog enricher adds.
    /// Use <c>{{</c> and <c>}}</c> for literal braces.
    /// </remarks>
    /// <param name="template">The template, which must contain <c>{Message}</c>.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    /// <exception cref="ArgumentException">The template has no <c>{Message}</c>, or a format baun can't write.</exception>
    public LoggingConfiguration OutputTemplate(string template)
    {
        ArgumentNullException.ThrowIfNull(template);

        MessageTemplate parsed = parser.Parse(template);
        var properties = parsed.Tokens.OfType<PropertyToken>().ToList();

        if (!properties.Any(property => property.PropertyName == "Message"))
        {
            throw new ArgumentException($"The output template '{template}' has no {{Message}}.", nameof(template));
        }

        foreach (PropertyToken property in properties)
        {
            if (property.PropertyName == "Timestamp" && property.Format is { } format)
            {
                try
                {
                    _ = DateTimeOffset.Now.ToString(format, CultureInfo.InvariantCulture);
                }
                catch (FormatException exception)
                {
                    throw new ArgumentException($"The output template '{template}' has an invalid timestamp format '{format}'.", nameof(template), exception);
                }
            }
            else if (property.PropertyName == "Level" && property.Format is not (null or "u3" or "w3" or "u" or "w"))
            {
                throw new ArgumentException(
                    $"The output template '{template}' has an unknown level format '{property.Format}'. Use u3, w3, u or w.", nameof(template));
            }
        }

        Template = parsed;
        return this;
    }

    /// <summary>
    /// Sets how the heading of each step, and of the warnings and errors before the summary, is written. Defaults to
    /// <see cref="StepHeaders.Box"/>.
    /// </summary>
    /// <remarks>
    /// The heading is written outside CI only. On CI, each step is in a log group named after it instead. baun writes
    /// nothing around the heading, so <paramref name="header"/> also writes any empty lines it wants before or after
    /// it.
    /// </remarks>
    /// <param name="header">Writes the heading, such as <see cref="StepHeaders.Underline"/>.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public LoggingConfiguration StepHeader(Action<StepHeaderContext> header)
    {
        ArgumentNullException.ThrowIfNull(header);

        Header = header;
        return this;
    }

    /// <summary>
    /// Sets how the summary of the steps at the end of a run is written. Defaults to <see cref="Summaries.Table"/>.
    /// </summary>
    /// <remarks>
    /// If it throws, the error is logged and <see cref="Summaries.Table"/> is written instead. The result of the build
    /// doesn't change.
    /// </remarks>
    /// <param name="summary">Writes the summary, or does nothing to leave it out.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public LoggingConfiguration Summary(Action<BuildSummaryContext> summary)
    {
        ArgumentNullException.ThrowIfNull(summary);

        SummaryWriter = summary;
        return this;
    }

    /// <summary>
    /// Sets how the last line of a run, after the summary, is written. Defaults to <see cref="Summaries.ResultLine"/>.
    /// </summary>
    /// <remarks>
    /// If it throws, the error is logged and <see cref="Summaries.ResultLine"/> is written instead. The result of the
    /// build doesn't change.
    /// </remarks>
    /// <param name="resultLine">Writes the result line, or does nothing to leave it out.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public LoggingConfiguration ResultLine(Action<BuildSummaryContext> resultLine)
    {
        ArgumentNullException.ThrowIfNull(resultLine);

        ResultLineWriter = resultLine;
        return this;
    }

    /// <summary>
    /// Changes the Serilog logger that writes the messages, such as to add a sink that writes them to a file too.
    /// </summary>
    /// <remarks>
    /// <paramref name="configure"/> runs after baun sets up its own console output and minimum level. This method can
    /// be called more than once.
    /// </remarks>
    /// <param name="configure">Changes the logger configuration.</param>
    /// <returns>This configuration, to chain further calls.</returns>
    public LoggingConfiguration Serilog(Action<LoggerConfiguration> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        serilog.Add(configure);
        return this;
    }

    internal static string FormatLevel(LogEventLevel level, string? format)
    {
        string name = level.ToString();
        string abbreviation = level switch
        {
            LogEventLevel.Verbose => "VRB",
            LogEventLevel.Debug => "DBG",
            LogEventLevel.Information => "INF",
            LogEventLevel.Warning => "WRN",
            LogEventLevel.Error => "ERR",
            _ => "FTL",
        };

        return format switch
        {
            "u3" => abbreviation,
            "w3" => abbreviation.ToLowerInvariant(),
            "u" => name.ToUpperInvariant(),
            "w" => name.ToLowerInvariant(),
            _ => name,
        };
    }
}
