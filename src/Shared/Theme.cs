using Spectre.Console;

namespace Baun;

/// <summary>
/// The colors, symbols and line styles of baun's console output.
/// </summary>
/// <remarks>
/// Highlighted text, such as step names, commands and the selected prompt choice, uses the primary color. Secondary
/// text is faint. Status lines start with a symbol, which falls back to ASCII on consoles without Unicode.
/// </remarks>
internal static class Theme
{
    public static readonly Style PrimaryStyle = new(Color.FromHex("#6b81ff"));
    public static readonly Style FaintStyle = new(Color.Grey);
    private static readonly Style _successStyle = new(Color.Green);
    private static readonly Style _errorStyle = new(Color.Red);
    private static readonly Style _warningStyle = new(Color.Yellow);

    public static string Accent(string text) => Paint(PrimaryStyle, text);
    public static string Faint(string text) => Paint(FaintStyle, text);
    public static string Success(string text) => Paint(_successStyle, text);
    public static string Error(string text) => Paint(_errorStyle, text);
    public static string Warning(string text) => Paint(_warningStyle, text);

    public static string Check(this IAnsiConsole console) => console.SupportsUnicode() ? "✓" : "+";
    public static string Cross(this IAnsiConsole console) => console.SupportsUnicode() ? "✗" : "x";
    public static string Chevron(this IAnsiConsole console) => console.SupportsUnicode() ? "›" : ">";

    /// <summary>
    /// Returns <paramref name="text"/> in a faint box with rounded corners, as markup. The box fits the text, but
    /// leaves room for at least <paramref name="minLength"/> characters.
    /// </summary>
    public static string Box(this IAnsiConsole console, string text, int minLength = 0)
    {
        bool unicode = console.SupportsUnicode();
        int width = Math.Max(text.GetCellWidth(), minLength) + 2;
        string horizontal = new(unicode ? '─' : '-', width);
        string vertical = Faint(unicode ? "│" : "|");
        string padding = new(' ', width - text.GetCellWidth() - 1);

        return $"{Faint(unicode ? $"╭{horizontal}╮" : $"+{horizontal}+")}\n" +
               $"{vertical} {Markup.Escape(text)}{padding}{vertical}\n" +
               Faint(unicode ? $"╰{horizontal}╯" : $"+{horizontal}+");
    }

    /// <summary>
    /// Returns <paramref name="text"/> over a faint line, as markup. The line is as long as the text but at least
    /// <paramref name="minLength"/> characters.
    /// </summary>
    public static string Underline(this IAnsiConsole console, string text, int minLength = 0)
    {
        string line = new(console.SupportsUnicode() ? '─' : '-', Math.Max(text.GetCellWidth(), minLength));

        return $"{Markup.Escape(text)}\n{Faint(line)}";
    }

    /// <summary>
    /// Returns <paramref name="text"/> in the primary color within a faint horizontal line, as markup. For a text
    /// shorter than <paramref name="minLength"/> characters, the line is extended as if the text had that length.
    /// </summary>
    public static string Rule(this IAnsiConsole console, string text, int minLength = 0)
    {
        char line = console.SupportsUnicode() ? '─' : '-';
        string end = new(line, Math.Max(minLength - text.GetCellWidth(), 0) + 2);

        return $"{Faint($"{line}{line} ")}{Accent(text)}{Faint($" {end}")}";
    }

    public static void WriteSuccess(this IAnsiConsole console, string markup) =>
        console.MarkupLine($"{Success(console.Check())} {markup}");

    public static void WriteError(this IAnsiConsole console, string markup) =>
        console.MarkupLine($"{Error($"{console.Cross()} Error:")} {markup}");

    public static void WriteWarning(this IAnsiConsole console, string markup) =>
        console.MarkupLine($"{Warning("! Warning:")} {markup}");

    /// <summary>
    /// The settings for writing exceptions, in the theme's colors.
    /// </summary>
    /// <remarks>
    /// Spectre.Console turns these styles into markup, so each one needs a color: <see cref="Style.Plain"/>
    /// and <see cref="Color.Default"/> would become empty markup and fail.
    /// </remarks>
    public static ExceptionSettings ExceptionSettings(ExceptionFormats format = ExceptionFormats.Default) => new()
    {
        Format = format,
        Style = new ExceptionStyle
        {
            Exception = _errorStyle,
            Message = _errorStyle,
            Method = PrimaryStyle,
            LineNumber = PrimaryStyle,
            ParameterType = FaintStyle,
            ParameterName = FaintStyle,
            Parenthesis = FaintStyle,
            Path = FaintStyle,
            NonEmphasized = FaintStyle,
            Dimmed = FaintStyle
        }
    };

    private static string Paint(Style style, string text) => $"[{style.ToMarkup()}]{Markup.Escape(text)}[/]";

    private static bool SupportsUnicode(this IAnsiConsole console) => console.Profile.Capabilities.Unicode;
}
