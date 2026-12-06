namespace Baun;

/// <summary>
/// Plugs the module <typeparamref name="TModule"/> into a build class or another module, so its steps and parameters
/// become part of the build.
/// </summary>
/// <remarks>
/// baun adds a property named after the module's class, or <see cref="Property"/>, that returns the module, so steps can
/// depend on its steps:
/// <code>
/// [Uses&lt;DotNetSteps&gt;]
/// partial class Build
/// {
///     Step Publish => _ => _
///         .DependsOn(DotNetSteps.Compile);
/// }
/// </code>
/// A run has one instance of each module, however many classes use it.
/// </remarks>
/// <typeparam name="TModule">A class marked with <see cref="ModuleAttribute"/>.</typeparam>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class UsesAttribute<TModule> : Attribute
    where TModule : class, IBaunModule, new()
{
    /// <summary>
    /// Gets or sets the prefix of the module's step and parameter names, in place of its
    /// <see cref="ModuleAttribute.Prefix"/>. The prefix of the build class wins over that of a module.
    /// </summary>
    public string? Prefix { get; init; }

    /// <summary>
    /// Gets or sets the name of the property that returns the module. Defaults to the name of the module's class. Set it
    /// when the class already has a member of that name, or uses two modules whose classes have the same name.
    /// </summary>
    public string? Property { get; init; }
}
