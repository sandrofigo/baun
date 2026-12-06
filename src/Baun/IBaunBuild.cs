using System.ComponentModel;

namespace Baun;

/// <summary>
/// A class whose steps and parameters baun can run: a build class or a module.
/// </summary>
/// <remarks>
/// You don't implement this interface yourself. The baun source generator implements it for every
/// <c>partial</c> class that contains steps, is marked with <see cref="ModuleAttribute"/> or uses modules.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IBaunModule
{
    /// <summary>
    /// Gets the prefix of a module's step and parameter names from <see cref="ModuleAttribute.Prefix"/>, or
    /// <see langword="null"/> to use the name of its type.
    /// </summary>
    string? Prefix => null;

    /// <summary>
    /// Gets all steps, in the order they are declared.
    /// </summary>
    IReadOnlyList<BaunStep> GetSteps();

    /// <summary>
    /// Gets all parameters, that is the fields and properties marked with <see cref="ParameterAttribute"/>.
    /// </summary>
    IReadOnlyList<BaunParameter> GetParameters();

    /// <summary>
    /// Gets the modules this class uses, from its <see cref="UsesAttribute{TModule}"/> attributes.
    /// </summary>
    IReadOnlyList<BaunModuleSlot> GetModules() => [];
}

/// <summary>
/// A build class whose steps baun can run.
/// </summary>
/// <remarks>
/// You don't implement this interface yourself. The baun source generator implements it for every
/// <c>partial</c> build class.
/// </remarks>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IBaunBuild : IBaunModule
{
    /// <summary>
    /// Gets the entry step when it is a step of a module, or <see langword="null"/> when it is a step of the build class
    /// (see <see cref="BaunStep.IsEntry"/>) or there is none.
    /// </summary>
    BaunEntry? Entry => null;
}

/// <summary>
/// A step registered by the baun source generator.
/// </summary>
/// <param name="Name">The step's name, which is the name of the property that defines it.</param>
/// <param name="Definition">The value of the property that defines the step.</param>
/// <param name="IsEntry">Whether the step is marked with <see cref="EntryAttribute"/>.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record BaunStep(string Name, Step Definition, bool IsEntry = false);

/// <summary>
/// A parameter registered by the baun source generator.
/// </summary>
/// <param name="Name">The parameter's name: the <see cref="ParameterAttribute.Name"/>, or the name of the field or property.</param>
/// <param name="Type">The type of the field or property.</param>
/// <param name="Description">The description shown in the build's help, if any.</param>
/// <param name="Set">Sets the field or property to a value of <paramref name="Type"/>.</param>
/// <param name="IsRequired">
/// Whether every run needs a value: the field or property has a non-nullable reference type and no initial value.
/// </param>
/// <param name="MemberName">The name of the field or property, which <see cref="StepBuilder.Requires"/> refers to.</param>
/// <param name="Links">The module parameters this parameter passes its value to, from <see cref="LinkAttribute"/>.</param>
/// <param name="Get">Gets the value of the field or property. Only set for a parameter with <paramref name="Links"/>.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record BaunParameter(
    string Name,
    Type Type,
    string? Description,
    Action<object?> Set,
    bool IsRequired = false,
    string? MemberName = null,
    IReadOnlyList<BaunParameterLink>? Links = null,
    Func<object?>? Get = null);

/// <summary>
/// A module parameter that a parameter passes its value to, registered by the baun source generator.
/// </summary>
/// <param name="Module">The type of the module.</param>
/// <param name="Parameter">The name of the module's parameter, without the module's prefix.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record BaunParameterLink(Type Module, string Parameter);

/// <summary>
/// A module that a build class or another module uses, registered by the baun source generator.
/// </summary>
/// <param name="Type">The type of the module.</param>
/// <param name="Create">Creates the module.</param>
/// <param name="Set">Assigns the module's one instance of the run to the class that uses it.</param>
/// <param name="Prefix">The prefix from <see cref="UsesAttribute{TModule}.Prefix"/>, if any.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record BaunModuleSlot(Type Type, Func<IBaunModule> Create, Action<IBaunModule> Set, string? Prefix = null);

/// <summary>
/// An entry step that is a step of a module, registered by the baun source generator.
/// </summary>
/// <param name="Module">The type of the module.</param>
/// <param name="Step">The name of the step, without the module's prefix.</param>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record BaunEntry(Type Module, string Step);
