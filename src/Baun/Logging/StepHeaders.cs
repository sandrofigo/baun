using Spectre.Console;

namespace Baun.Logging;

/// <summary>
/// The built-in step headings, to pass to <see cref="LoggingConfiguration.StepHeader"/>.
/// </summary>
/// <remarks>
/// Each writes an empty line before and after the heading. The headings of short step names are as wide as the heading of
/// the warnings and errors before the summary, so they line up.
/// </remarks>
public static class StepHeaders
{
    /// <summary>
    /// The title of the heading of the warnings and errors before the summary.
    /// </summary>
    internal const string RecapTitle = "Errors and Warnings";

    /// <summary>
    /// Writes the title in a faint box with rounded corners. This is the default.
    /// </summary>
    /// <param name="context">The heading to write.</param>
    public static void Box(StepHeaderContext context) =>
        Write(context, (console, title) => console.Box(title, RecapTitle.Length));

    /// <summary>
    /// Writes the title over a faint line.
    /// </summary>
    /// <param name="context">The heading to write.</param>
    public static void Underline(StepHeaderContext context) =>
        Write(context, (console, title) => console.Underline($" {title}", RecapTitle.Length + 1));

    /// <summary>
    /// Writes the title in the primary color within a faint horizontal line.
    /// </summary>
    /// <param name="context">The heading to write.</param>
    public static void Line(StepHeaderContext context) =>
        Write(context, (console, title) => console.Rule(title, RecapTitle.Length));

    private static void Write(StepHeaderContext context, Func<IAnsiConsole, string, string> markup)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.Console.WriteLine();
        context.Console.MarkupLine(markup(context.Console, context.Title));
        context.Console.WriteLine();
    }
}
