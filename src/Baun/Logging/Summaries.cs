using System.Globalization;
using Spectre.Console;

namespace Baun.Logging;

/// <summary>
/// The built-in summary and result line, to pass to <see cref="LoggingConfiguration.Summary"/> and
/// <see cref="LoggingConfiguration.ResultLine"/>.
/// </summary>
public static class Summaries
{
    /// <summary>
    /// Writes the steps as a table with their status and duration, after an empty line. This is the default summary.
    /// </summary>
    /// <param name="context">The result of the run.</param>
    public static void Table(BuildSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        Table table = new Table()
            .Border(TableBorder.Simple)
            .BorderStyle(Theme.FaintStyle)
            .AddColumn(new TableColumn(Theme.Faint("Step")).PadLeft(0))
            .AddColumn(new TableColumn(Theme.Faint("Status")))
            .AddColumn(new TableColumn(Theme.Faint("Duration")).RightAligned().PadRight(0));

        foreach (StepResult result in context.Steps)
        {
            Func<string, string> paint = result.Status switch
            {
                StepStatus.Succeeded => Theme.Success,
                StepStatus.Failed or StepStatus.Canceled => Theme.Error,
                StepStatus.NotRun => Theme.Warning,
                _ => Theme.Faint
            };

            table.AddRow(
                paint(result.Name),
                paint(result.Status is StepStatus.NotRun ? "Not run" : result.Status.ToString()),
                paint(result.Duration is { } duration ? FormatDuration(duration) : "-"));
        }

        // The simple border starts with an empty line, which separates the table from the step output.
        context.Console.Write(table);
    }

    /// <summary>
    /// Writes whether the build succeeded, failed or was canceled and how long it took, such as
    /// <c>✓ Build succeeded in 12s</c>. This is the default result line.
    /// </summary>
    /// <param name="context">The result of the run.</param>
    public static void ResultLine(BuildSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        IAnsiConsole console = context.Console;

        console.MarkupLine(context.Succeeded
            ? Theme.Success($"{console.Check()} Build succeeded in {FormatDuration(context.Duration)}")
            : Theme.Error($"{console.Cross()} Build {(context.Canceled ? "canceled" : "failed")} after {FormatDuration(context.Duration)}"));
    }

    /// <summary>
    /// Returns <paramref name="duration"/> in whole seconds, rounded down, or <c>&lt; 1s</c>.
    /// </summary>
    internal static string FormatDuration(TimeSpan duration) =>
        duration.TotalSeconds < 1
            ? "< 1s"
            : string.Create(CultureInfo.InvariantCulture, $"{Math.Floor(duration.TotalSeconds):0}s");
}
