using System.ComponentModel;

namespace Baun;

/// <summary>
/// Lists the steps and parameters of a module, private ones included, so the baun source generator can check
/// <see cref="EntryAttribute"/> and <see cref="LinkAttribute"/> against a module of another assembly.
/// </summary>
/// <remarks>
/// You don't add this attribute yourself. The baun source generator adds it to every module.
/// </remarks>
/// <param name="steps">The names of the steps.</param>
/// <param name="parameters">The names of the parameters, without the module's prefix.</param>
/// <param name="parameterTypes">The fully qualified types of <paramref name="parameters"/>, such as <c>string</c>.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class BaunModuleMembersAttribute(string[] steps, string[] parameters, string[] parameterTypes) : Attribute
{
    /// <summary>
    /// Gets the names of the steps.
    /// </summary>
    public IReadOnlyList<string> Steps { get; } = steps;

    /// <summary>
    /// Gets the names of the parameters, without the module's prefix.
    /// </summary>
    public IReadOnlyList<string> Parameters { get; } = parameters;

    /// <summary>
    /// Gets the fully qualified types of the parameters.
    /// </summary>
    public IReadOnlyList<string> ParameterTypes { get; } = parameterTypes;
}
