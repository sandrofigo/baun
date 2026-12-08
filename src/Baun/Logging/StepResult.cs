namespace Baun.Logging;

/// <summary>
/// How a step of a run ended.
/// </summary>
public enum StepStatus
{
    /// <summary>
    /// The step ran and succeeded.
    /// </summary>
    Succeeded,

    /// <summary>
    /// The step ran and failed.
    /// </summary>
    Failed,

    /// <summary>
    /// The step was skipped with <c>--skip</c> or because one of its conditions is false.
    /// </summary>
    Skipped,

    /// <summary>
    /// The step would have run, but didn't because a previous step or hook failed, or the build was canceled.
    /// </summary>
    NotRun,

    /// <summary>
    /// The step ran and stopped because the build was canceled, such as with Ctrl+C.
    /// </summary>
    Canceled,
}

/// <summary>
/// The result of a step in a run, as listed by <see cref="BuildSummaryContext"/>.
/// </summary>
/// <param name="Name">The name of the step.</param>
/// <param name="Status">How the step ended.</param>
/// <param name="Duration">How long the step ran, or <see langword="null"/> when it didn't run.</param>
public sealed record StepResult(string Name, StepStatus Status, TimeSpan? Duration);
