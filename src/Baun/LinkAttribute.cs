namespace Baun;

/// <summary>
/// Passes the value of a parameter to parameters of the modules its class uses.
/// </summary>
/// <remarks>
/// Name each module parameter with <c>nameof</c>, or with its full name as on the command line:
/// <code>
/// [Parameter("Configuration to build")]
/// [Link(nameof(DotNetSteps.Configuration), "NuGet.Configuration")]
/// string Configuration = "Debug";
/// </code>
/// A module parameter gets the parameter's value, including its initial value, unless the module parameter has a value
/// of its own, such as from <c>--dotnet.configuration</c>. baun reports a compiler error for a module parameter it
/// can't find.
/// </remarks>
/// <param name="parameters">The module parameters, such as <c>nameof(DotNetSteps.Configuration)</c> or <c>"DotNet.Configuration"</c>.</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true, Inherited = false)]
public sealed class LinkAttribute(params string[] parameters) : Attribute
{
    /// <summary>
    /// Gets the module parameters.
    /// </summary>
    public IReadOnlyList<string> Parameters { get; } = parameters;
}
