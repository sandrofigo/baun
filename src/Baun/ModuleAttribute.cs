namespace Baun;

/// <summary>
/// Marks a class as a module: a set of steps and parameters that builds plug in with <see cref="UsesAttribute{TModule}"/>.
/// </summary>
/// <remarks>
/// A module is a <c>partial</c> class with steps and parameters, like a build class. It can live in the build or in a
/// library that builds reference, such as a NuGet package:
/// <code>
/// [Module(Prefix = "DotNet")]
/// public partial class DotNetSteps
/// {
///     [Parameter("Configuration to build")]
///     public string Configuration = "Release";
///
///     public Step Compile => _ => _
///         .Executes(() => DotNet.Build(s => s.Configuration(Configuration)));
/// }
/// </code>
/// Its steps and parameters are named with its prefix, such as <c>baun DotNet.Compile --dotnet.configuration Debug</c>.
/// baun reports a compiler error when a parameter's name matches a parameter of the build or of another module.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModuleAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the prefix of the module's step and parameter names. Defaults to the name of the class.
    /// </summary>
    public string? Prefix { get; init; }
}
