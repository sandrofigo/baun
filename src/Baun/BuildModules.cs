namespace Baun;

/// <summary>
/// The build class or a module of a run, with its prefix and its parameters under their full names.
/// </summary>
/// <param name="Instance">The build class, or the run's single instance of the module.</param>
/// <param name="Prefix">The prefix of a module's step and parameter names, or <see langword="null"/> for the build class.</param>
/// <param name="Parameters">
/// The parameters under their full names. A module's parameters include its prefix, such as
/// <c>DotNet.Configuration</c>.
/// </param>
internal sealed record BuildOwner(IBaunModule Instance, string? Prefix, IReadOnlyList<BaunParameter> Parameters)
{
    /// <summary>
    /// Returns the full name of a step or parameter of this owner, such as <c>DotNet.Compile</c> for <c>Compile</c>.
    /// </summary>
    public string FullName(string name) => Prefix is null ? name : $"{Prefix}.{name}";
}

/// <summary>
/// The build class and the modules it uses, directly or through other modules, with one instance of each module.
/// </summary>
internal sealed class BuildModules
{
    private BuildModules(IReadOnlyList<BuildOwner> owners, IReadOnlyList<ParameterLink> links)
    {
        Owners = owners;
        Links = links;
        Parameters = [.. owners.SelectMany(owner => owner.Parameters)];
    }

    /// <summary>
    /// Gets the build class, then the modules in the order they were found.
    /// </summary>
    public IReadOnlyList<BuildOwner> Owners { get; }

    /// <summary>
    /// Gets the parameters of the build class and all modules.
    /// </summary>
    public IReadOnlyList<BaunParameter> Parameters { get; }

    /// <summary>
    /// Gets the module parameters that get the value of another parameter, from <see cref="LinkAttribute"/>.
    /// </summary>
    public IReadOnlyList<ParameterLink> Links { get; }

    /// <summary>
    /// Creates every module that <paramref name="build"/> uses, assigns it to the classes that use it, and gives it its
    /// prefix.
    /// </summary>
    /// <remarks>
    /// A module's prefix is, in order: the one the build class gives it with <see cref="UsesAttribute{TModule}.Prefix"/>,
    /// the one the first module that uses it gives it, its own <see cref="ModuleAttribute.Prefix"/>, or its type's name.
    /// </remarks>
    /// <exception cref="BuildConfigurationException">Two modules have the same prefix, or a prefix isn't valid.</exception>
    public static BuildModules Resolve(IBaunBuild build)
    {
        var instances = new Dictionary<Type, IBaunModule>();
        var prefixes = new Dictionary<Type, string>();
        var order = new List<Type>();
        var pending = new Queue<IBaunModule>([build]);

        // The build class is visited first, so the prefixes it gives win over those of modules.
        while (pending.TryDequeue(out IBaunModule? owner))
        {
            foreach (BaunModuleSlot slot in owner.GetModules())
            {
                if (!instances.TryGetValue(slot.Type, out IBaunModule? module))
                {
                    module = slot.Create();
                    instances.Add(slot.Type, module);
                    order.Add(slot.Type);
                    pending.Enqueue(module);
                }

                slot.Set(module);

                if (slot.Prefix is { } prefix)
                {
                    prefixes.TryAdd(slot.Type, prefix);
                }
            }
        }

        var owners = new List<BuildOwner> { new(build, null, build.GetParameters()) };
        var byPrefix = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        foreach (Type type in order)
        {
            IBaunModule module = instances[type];
            string prefix = prefixes.GetValueOrDefault(type) ?? module.Prefix ?? type.Name;

            if (prefix.Length == 0 || !prefix.All(char.IsLetterOrDigit))
            {
                throw new BuildConfigurationException($"Module {type.Name} has the prefix \"{prefix}\", but a prefix can only contain letters and digits.");
            }

            if (!byPrefix.TryAdd(prefix, type))
            {
                throw new BuildConfigurationException(
                    $"Modules {byPrefix[prefix].Name} and {type.Name} both have the prefix {prefix}. Give one another prefix with [Uses<{type.Name}>(Prefix = \"...\")] on the build class.");
            }

            owners.Add(new BuildOwner(module, prefix, [.. module.GetParameters().Select(parameter => parameter with { Name = $"{prefix}.{parameter.Name}" })]));
        }

        return new BuildModules(owners, ResolveLinks(owners));
    }

    /// <summary>
    /// Returns the module parameters each parameter links to. The source generator checks that they exist and have the
    /// same type, so they're found by their exact names.
    /// </summary>
    private static List<ParameterLink> ResolveLinks(List<BuildOwner> owners) =>
    [
        .. from owner in owners
           from source in owner.Parameters
           from link in source.Links ?? []
           let module = owners.First(item => item.Prefix is not null && item.Instance.GetType() == link.Module)
           select new ParameterLink(source, module.Parameters.First(parameter => parameter.Name == module.FullName(link.Parameter))),
    ];
}
