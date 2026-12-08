namespace Baun;

/// <summary>
/// Names the step that runs when no step is named on the command line.
/// </summary>
/// <remarks>
/// Put it on the build class and name the step with <c>nameof</c>, so the compiler checks it:
/// <code>
/// [Entry(nameof(Test))]
/// partial class Build
/// {
///     Step Test => _ => _
///         .Executes(() => { });
/// }
/// </code>
/// A step of a module that the class uses works too. Name it with <c>nameof(DotNetSteps.Test)</c> or with its full
/// name, such as <c>"DotNet.Test"</c>. baun reports a compiler error if the name doesn't belong to a step.
/// </remarks>
/// <param name="step">The name of the entry step, for example <c>nameof(Test)</c>.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class EntryAttribute(string step) : Attribute
{
    /// <summary>
    /// Gets the name of the entry step.
    /// </summary>
    public string StepName { get; } = step;
}
