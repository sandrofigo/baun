using Spectre.Console;

namespace Baun.Logging;

/// <summary>
/// The heading to write, which <see cref="LoggingConfiguration.StepHeader"/> gets.
/// </summary>
public sealed class StepHeaderContext
{
    internal StepHeaderContext(string title, int? number, int? count, IAnsiConsole console)
    {
        Title = title;
        Number = number;
        Count = count;
        Console = console;
    }

    /// <summary>
    /// Gets the name of the step, or <c>Errors and Warnings</c> for the warnings and errors before the summary.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the position of the step among the steps of the run that have work, starting at 1, or <see langword="null"/>
    /// for the warnings and errors. A step that is skipped still has its number.
    /// </summary>
    public int? Number { get; }

    /// <summary>
    /// Gets the number of steps of the run that have work, or <see langword="null"/> for the warnings and errors.
    /// </summary>
    public int? Count { get; }

    /// <summary>
    /// Gets the console baun writes to, for output with Spectre.Console.
    /// </summary>
    public IAnsiConsole Console { get; }

    /// <summary>
    /// Gets the output of <see cref="Console"/> as a writer, for plain text or other console libraries.
    /// </summary>
    public TextWriter Out => Console.Profile.Out.Writer;
}
