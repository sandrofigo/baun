using System.Globalization;
using System.Text;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace Baun.Logging;

/// <summary>
/// Writes each log event to a console as one line in the theme's colors, formatted by an output template such as
/// <c>HH:mm:ss LVL message</c>.
/// </summary>
/// <remarks>
/// Property values are written in the primary color. Strings are written without quotes, and values are formatted in the
/// invariant culture. Further lines of a message are indented to the column the message starts in.
/// </remarks>
/// <param name="console">The console to write to.</param>
/// <param name="outputTemplate">
/// The template of each line (see <see cref="LoggingConfiguration.OutputTemplate"/>). Defaults to
/// <see cref="LoggingConfiguration.DefaultOutputTemplate"/>.
/// </param>
internal sealed class AnsiConsoleSink(IAnsiConsole console, MessageTemplate? outputTemplate = null) : ILogEventSink
{
    private static readonly MessageTemplate defaultTemplate = new MessageTemplateParser().Parse(LoggingConfiguration.DefaultOutputTemplate);

    private readonly MessageTemplate template = outputTemplate ?? defaultTemplate;

    private readonly Lock gate = new();

    public void Emit(LogEvent logEvent) => Write(logEvent, fullException: true);

    /// <summary>
    /// Writes <paramref name="logEvent"/> followed by its exception. The exception is written in full with its stack
    /// trace or, when <paramref name="fullException"/> is <see langword="false"/>, as its type and message only,
    /// indented like the message.
    /// </summary>
    /// <param name="logEvent">The message to write.</param>
    /// <param name="fullException">Whether to write the whole exception or only its type and message.</param>
    /// <param name="source">Where the message comes from, such as the step, written with a colon before the message.</param>
    public void Write(LogEvent logEvent, bool fullException, string? source = null)
    {
        var head = new StringBuilder();
        var body = new StringBuilder();
        bool inBody = false;

        foreach (MessageTemplateToken token in template.Tokens)
        {
            if (token is PropertyToken { PropertyName: "Message" })
            {
                inBody = true;
                body.Append(source is null ? string.Empty : $"{Theme.Faint($"{source}:")} ");
                body.Append(RenderMessage(logEvent));
                continue;
            }

            (inBody ? body : head).Append(token switch
            {
                PropertyToken property => RenderProperty(logEvent, property),
                TextToken text => string.IsNullOrWhiteSpace(text.Text) ? Markup.Escape(text.Text) : Theme.Faint(text.Text),
                _ => Markup.Escape(token.ToString() ?? string.Empty),
            });
        }

        if (!fullException && logEvent.Exception is { } summarized)
        {
            body.Append('\n').Append(Theme.Error($"{summarized.GetType().Name}: {summarized.Message}"));
        }

        // Further lines start in the column the message starts in.
        string prefix = Markup.Remove(head.ToString()).ReplaceLineEndings("\n");
        string indent = new(' ', prefix[(prefix.LastIndexOf('\n') + 1)..].GetCellWidth());
        string line = head + body.ToString().ReplaceLineEndings("\n" + indent);

        lock (gate)
        {
            console.Write(new Unwrapped(new Markup(line)));
            console.WriteLine();

            if (fullException && logEvent.Exception is { } exception)
            {
                console.WriteException(exception, Theme.ExceptionSettings(ExceptionFormats.ShortenPaths));
            }
        }
    }

    /// <summary>
    /// Returns a value of the output template other than the message, as markup: the timestamp, the level, or a
    /// property of <paramref name="logEvent"/>. A property the event doesn't have is empty.
    /// </summary>
    private static string RenderProperty(LogEvent logEvent, PropertyToken property)
    {
        switch (property.PropertyName)
        {
            case "Timestamp":
                string timestamp = logEvent.Timestamp.ToLocalTime().ToString(property.Format ?? "HH:mm:ss", CultureInfo.InvariantCulture);
                return Theme.Faint(Align(timestamp, property.Alignment));

            case "Level":
                string level = Align(LoggingConfiguration.FormatLevel(logEvent.Level, property.Format), property.Alignment);
                return logEvent.Level switch
                {
                    LogEventLevel.Verbose or LogEventLevel.Debug => Theme.Faint(level),
                    LogEventLevel.Information => Theme.Accent(level),
                    LogEventLevel.Warning => Theme.Warning(level),
                    _ => Theme.Error(level),
                };

            default:
                string value = logEvent.Properties.TryGetValue(property.PropertyName, out LogEventPropertyValue? found)
                    ? Render(found, property.Format)
                    : string.Empty;
                value = Align(value, property.Alignment);
                return value.Length == 0 ? string.Empty : Theme.Accent(value);
        }
    }

    /// <summary>
    /// Returns the message of <paramref name="logEvent"/> as markup.
    /// </summary>
    private string RenderMessage(LogEvent logEvent)
    {
        var markup = new StringBuilder();

        foreach (MessageTemplateToken token in logEvent.MessageTemplate.Tokens)
        {
            if (token is PropertyToken property)
            {
                markup.Append(logEvent.Properties.TryGetValue(property.PropertyName, out LogEventPropertyValue? value)
                    ? value is ScalarValue { Value: CommandLine command }
                        ? $"{Theme.Faint(console.Chevron())} {Theme.Accent(command.Text)}"
                        : Theme.Accent(Align(Render(value, property.Format), property.Alignment))
                    : Markup.Escape(property.ToString() ?? string.Empty));
            }
            else
            {
                markup.Append(Markup.Escape(token is TextToken text ? text.Text : token.ToString() ?? string.Empty));
            }
        }

        return markup.ToString();
    }

    private static string Render(LogEventPropertyValue value, string? format) => value switch
    {
        ScalarValue { Value: string text } => text,
        ScalarValue { Value: IFormattable formattable } => formattable.ToString(format, CultureInfo.InvariantCulture),
        ScalarValue { Value: null } => "null",
        ScalarValue scalar => scalar.Value.ToString() ?? string.Empty,
        _ => value.ToString(format, CultureInfo.InvariantCulture),
    };

    private static string Align(string text, Alignment? alignment) =>
        alignment is not { } value ? text
        : value.Direction == AlignmentDirection.Left ? text.PadRight(value.Width)
        : text.PadLeft(value.Width);

    /// <summary>
    /// Renders <paramref name="inner"/> without wrapping it at the console width, so a long line, such as a path in a
    /// tool's output, stays one line. Terminals wrap it themselves, and CI logs, whose width is only guessed, keep it
    /// whole.
    /// </summary>
    private sealed class Unwrapped(IRenderable inner) : IRenderable
    {
        private const int Unlimited = 1_000_000;

        public Measurement Measure(RenderOptions options, int maxWidth) => inner.Measure(options, Unlimited);

        public IEnumerable<Segment> Render(RenderOptions options, int maxWidth) => inner.Render(options, Unlimited);
    }
}
