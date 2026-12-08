using Spectre.Console;

namespace Baun.Logging;

/// <summary>
/// The result of a run, passed to <see cref="LoggingConfiguration.Summary"/> and <see cref="LoggingConfiguration.ResultLine"/>.
/// </summary>
public sealed class BuildSummaryContext
{
    internal BuildSummaryContext(IReadOnlyList<StepResult> steps, bool succeeded, TimeSpan duration, IAnsiConsole console)
    {
        Steps = steps;
        Succeeded = succeeded;
        Duration = duration;
        Console = console;
    }

    /// <summary>
    /// Gets the steps of the run in the order they ran. A group, which has no work of its own, is only listed when it failed.
    /// </summary>
    public IReadOnlyList<StepResult> Steps { get; }

    /// <summary>
    /// Gets whether the build succeeded.
    /// </summary>
    public bool Succeeded { get; }

    /// <summary>
    /// Gets how long the steps and the build hooks ran.
    /// </summary>
    public TimeSpan Duration { get; }

    /// <summary>
    /// Gets the console baun writes to, for output with Spectre.Console.
    /// </summary>
    public IAnsiConsole Console { get; }

    /// <summary>
    /// Gets the output of <see cref="Console"/> as a writer, for plain text or other console libraries.
    /// </summary>
    public TextWriter Out => Console.Profile.Out.Writer;
}
