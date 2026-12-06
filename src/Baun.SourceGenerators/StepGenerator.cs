using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Baun.SourceGenerators;

/// <summary>
/// Completes every build class, that is every class with properties of type <c>Step</c> or that uses modules, by implementing
/// <c>IBaunBuild</c> and registering each step under its property name. The step named by the class's
/// <c>[Entry]</c> attribute is marked as the entry step. A module, a class marked with <c>[Module]</c>, gets
/// <c>IBaunModule</c>, and a class with <c>[Uses&lt;T&gt;]</c> gets a property for each module it uses.
/// <para>
/// In an executable without top-level statements or a <c>Main</c> method, it also adds an entry point that runs
/// the build class, so a build doesn't need to write one.
/// </para>
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class StepGenerator : IIncrementalGenerator
{
    private const string Category = "Baun";

    private static readonly DiagnosticDescriptor BuildClassMustBePartial = new(
        id: "BAUN001",
        title: "Build class must be partial",
        messageFormat: "The build class '{0}' must be declared 'partial' so baun can register its steps",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor BuildClassNotSupported = new(
        id: "BAUN002",
        title: "Build class is not supported",
        messageFormat: "The build class '{0}' must be a non-generic top-level class",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor EntryIsNotAStep = new(
        id: "BAUN004",
        title: "Entry is not a step",
        messageFormat: "The [Entry] of build class '{0}' must name one of its steps, but '{1}' is not a step. Use nameof, for example [Entry(nameof(Test))].",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor MultipleBuildClasses = new(
        id: "BAUN005",
        title: "More than one build class without an entry point",
        messageFormat: "baun can't choose which build class to run: {0}. Run one yourself, for example with 'await BaunBuild.RunAsync<{1}>();'.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor StepNamesDifferOnlyInCase = new(
        id: "BAUN006",
        title: "Step names differ only in case",
        messageFormat: "The build class '{0}' has steps whose names differ only in case: {1}. Step names are case-insensitive on the command line, so rename one of them.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor StepNameIsCliCommand = new(
        id: "BAUN007",
        title: "Step name is a baun tool command",
        messageFormat: "The step '{0}' has the same name as the baun tool's '{1}' command, so 'baun {1}' runs the command. Run the step with 'baun --step {0}'.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ParameterMustBeWritable = new(
        id: "BAUN008",
        title: "Parameter must be writable",
        messageFormat: "The parameter '{0}' must be a non-static field that isn't const, or a non-static property with a set accessor, so baun can set it",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ParameterTypeNotSupported = new(
        id: "BAUN009",
        title: "Parameter type is not supported",
        messageFormat: "The parameter '{0}' has the type '{1}', which baun can't set. Use string, bool, char, a number type, an enum, Guid, Uri, TimeSpan, AbsolutePath, Solution, Project, a nullable of these, or an array of them.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ParameterNotInBuildClass = new(
        id: "BAUN010",
        title: "Parameter is not in a build class",
        messageFormat: "The parameter '{0}' is in '{1}', which has no steps, so baun never sets it. Move it to the build class.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ParameterNameConflicts = new(
        id: "BAUN011",
        title: "Parameter name conflicts",
        messageFormat: "The parameter '{0}' conflicts with {1}. Names match case-insensitively and ignore '-' and '_', so rename it or set another name with [Parameter(Name = \"...\")].",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ParameterHidesOption = new(
        id: "BAUN012",
        title: "Parameter hides a built-in option",
        messageFormat: "The parameter '{0}' takes over the built-in option '--{1}', which stays available as '--baun-{1}'. Set another name with [Parameter(Name = \"...\")] to keep '--{1}'.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor StepMustBeProperty = new(
        id: "BAUN013",
        title: "Step must be a property",
        messageFormat: "The method '{0}' returns a Step, but steps are properties. Declare it as 'Step {0} => _ => _'.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor StepMustNotBeStatic = new(
        id: "BAUN014",
        title: "Step must not be static",
        messageFormat: "The step '{0}' is static, but steps are instance properties. Remove 'static'.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ModuleClassNotSupported = new(
        id: "BAUN015",
        title: "Module class is not supported",
        messageFormat: "The module class '{0}' must be a non-generic top-level class declared 'partial'",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor UsesTypeIsNotAModule = new(
        id: "BAUN016",
        title: "Used type is not a module",
        messageFormat: "'{0}' can't be used as a module because it isn't marked with [Module]",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor DuplicatePrefix = new(
        id: "BAUN017",
        title: "Modules have the same prefix",
        messageFormat: "The modules {1} all have the prefix '{0}'. Give them different prefixes with [Uses<T>(Prefix = \"...\")].",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor LinkTargetNotFound = new(
        id: "BAUN018",
        title: "Link target not found",
        messageFormat: "The parameter '{0}' can't link to '{1}': {2}",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor EntryOnModule = new(
        id: "BAUN019",
        title: "Entry on a module has no effect",
        messageFormat: "The [Entry] of module '{0}' has no effect. Only the [Entry] of the build class names the entry step.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor InvalidPrefix = new(
        id: "BAUN020",
        title: "Prefix is not valid",
        messageFormat: "The prefix '{0}' must not be empty and can only contain letters and digits",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ConflictingPrefixes = new(
        id: "BAUN021",
        title: "Modules give a module different prefixes",
        messageFormat: "Modules give the module '{0}' different prefixes: {1}. It gets '{2}'. Set its prefix with [Uses<{0}>(Prefix = \"...\")] on the build class.",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ModulePropertyConflicts = new(
        id: "BAUN022",
        title: "Module property name conflicts",
        messageFormat: "The property '{0}' for the module '{1}' can't be added because {2}. Name it with [Uses<{1}>(Property = \"...\")].",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    /// <summary>The built-in options of a build, which parameters can't be named after, normalized.</summary>
    private static readonly string[] ReservedParameterNames = new[] { "HELP", "H", "VERSION", "V" };

    /// <summary>The built-in options a parameter can take over, normalized, with their names.</summary>
    private static readonly Dictionary<string, string> HideableOptions = new()
    {
        ["PLAN"] = "plan",
        ["STEP"] = "step",
        ["VERBOSITY"] = "verbosity",
    };

    /// <summary>The prefix of the names under which every built-in option stays available, such as <c>--baun-plan</c>, normalized.</summary>
    private const string OptionPrefix = "BAUN";

    /// <summary>
    /// The property added to every build class that returns the repository's root directory, unless the class already
    /// has a member with this name.
    /// </summary>
    private const string RootDirectoryName = "RootDirectory";

    private const string TempDirectoryName = "TempDirectory";

    private const string IsLocalBuildName = "IsLocalBuild";

    private const string IsCIBuildName = "IsCIBuild";

    /// <summary>The members baun can add to a build class, which a module property can't be named after.</summary>
    private static readonly string[] GeneratedMemberNames = new[] { RootDirectoryName, TempDirectoryName, IsLocalBuildName, IsCIBuildName };

    /// <summary>The prefix of the field that holds a module a class uses.</summary>
    private const string ModuleFieldPrefix = "__baun";

    /// <summary>The attribute that lists the steps and parameters of a module for builds in other assemblies.</summary>
    private const string ModuleMembersAttributeName = "BaunModuleMembersAttribute";

    /// <summary>The baun tool's commands, which take precedence over steps with the same name.</summary>
    private static readonly string[] CliCommands = new[] { "init" };

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var steps = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsStepPropertyCandidate(node),
                transform: static (context, cancellationToken) => GetStepProperty(context, cancellationToken))
            .Where(static step => step is not null)
            .Select(static (step, _) => step!)
            .Collect();

        var owners = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsOwnerCandidate(node),
                transform: static (context, cancellationToken) => GetOwner(context, cancellationToken))
            .Where(static owner => owner is not null)
            .Select(static (owner, _) => owner!)
            .Collect();

        // Whether the code already has an entry point: top-level statements or a static Main method.
        var hasEntryPoint = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsEntryPoint(node),
                transform: static (_, _) => true)
            .Collect()
            .Select(static (entryPoints, _) => !entryPoints.IsEmpty);

        var isExecutable = context.CompilationProvider
            .Select(static (compilation, _) => compilation.Options.OutputKind is OutputKind.ConsoleApplication or OutputKind.WindowsApplication);

        var needsEntryPoint = hasEntryPoint
            .Combine(isExecutable)
            .Select(static (pair, _) => !pair.Left && pair.Right);

        var parameters = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "Baun.ParameterAttribute",
                predicate: static (node, _) => node is VariableDeclaratorSyntax or PropertyDeclarationSyntax,
                transform: static (context, _) => GetParameterMember(context))
            .Where(static parameter => parameter is not null)
            .Select(static (parameter, _) => parameter!)
            .Collect();

        var stepMethods = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsStepMethodCandidate(node),
                transform: static (context, cancellationToken) => GetStepMethod(context, cancellationToken))
            .Where(static method => method is not null)
            .Select(static (method, _) => method!);

        context.RegisterSourceOutput(
            stepMethods,
            static (context, method) => context.ReportDiagnostic(Diagnostic.Create(StepMustBeProperty, method.Location?.ToLocation(), method.Name)));

        var staticSteps = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (node, _) => IsStepPropertyCandidate(node),
                transform: static (context, cancellationToken) => GetStaticStep(context, cancellationToken))
            .Where(static step => step is not null)
            .Select(static (step, _) => step!);

        context.RegisterSourceOutput(
            staticSteps,
            static (context, step) => context.ReportDiagnostic(Diagnostic.Create(StepMustNotBeStatic, step.Location?.ToLocation(), step.Name)));

        context.RegisterSourceOutput(
            steps.Combine(owners).Combine(parameters).Combine(needsEntryPoint),
            static (context, pair) => Generate(context, pair.Left.Left.Left, pair.Left.Left.Right, pair.Left.Right, needsEntryPoint: pair.Right));
    }

    private static ParameterMember? GetParameterMember(GeneratorAttributeSyntaxContext context)
    {
        var attribute = context.Attributes.FirstOrDefault(item => item.AttributeClass is { } type && BaunSymbols.IsInBaunNamespace(type));

        if (attribute is null || context.TargetSymbol.ContainingType is not { } containingType)
        {
            return null;
        }

        var (type, isWritable, isReadOnly) = context.TargetSymbol switch
        {
            IFieldSymbol field => (field.Type, !field.IsStatic && !field.IsConst, field.IsReadOnly),
            IPropertySymbol property => (property.Type, !property.IsStatic && property.SetMethod is { IsInitOnly: false }, false),
            _ => (null, false, false),
        };

        if (type is null)
        {
            return null;
        }

        var description = attribute.ConstructorArguments.FirstOrDefault().Value as string;
        var name = attribute.NamedArguments.FirstOrDefault(argument => argument.Key == "Name").Value.Value as string;

        return new ParameterMember(
            TypeKey: containingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            TypeName: containingType.Name,
            MemberName: context.TargetSymbol.Name,
            Name: string.IsNullOrWhiteSpace(name) ? context.TargetSymbol.Name : name!,
            Description: description,
            Type: type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            TypeDisplayName: type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
            IsWritable: isWritable,
            IsReadOnly: isReadOnly,
            IsRequired: IsRequiredParameter(context.TargetNode, type),
            IsTypeSupported: IsSupportedParameterType(type),
            Location: LocationInfo.From(context.TargetSymbol.Locations.FirstOrDefault()));
    }

    /// <summary>
    /// Returns whether a parameter is required: a field or auto-property of a non-nullable reference type without an
    /// initial value, such as <c>Solution Solution;</c>. Without nullable reference types, no parameter is required.
    /// </summary>
    private static bool IsRequiredParameter(SyntaxNode declaration, ITypeSymbol type)
    {
        if (!type.IsReferenceType || type.NullableAnnotation != NullableAnnotation.NotAnnotated)
        {
            return false;
        }

        return declaration switch
        {
            VariableDeclaratorSyntax field => field.Initializer is null,
            PropertyDeclarationSyntax property => property.Initializer is null && IsAutoProperty(property),
            _ => false,
        };
    }

    private static bool IsAutoProperty(PropertyDeclarationSyntax property) =>
        property.ExpressionBody is null
        && property.AccessorList is { } accessors
        && accessors.Accessors.All(accessor => accessor.Body is null && accessor.ExpressionBody is null);

    /// <summary>
    /// Returns whether baun can convert text to <paramref name="type"/>: a supported scalar, or a one-dimensional array
    /// of a supported scalar that isn't nullable.
    /// </summary>
    private static bool IsSupportedParameterType(ITypeSymbol type) =>
        type is IArrayTypeSymbol { Rank: 1 } array
            ? !IsNullableValueType(array.ElementType) && IsSupportedScalar(array.ElementType)
            : IsSupportedScalar(type);

    private static bool IsNullableValueType(ITypeSymbol type) =>
        type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };

    private static bool IsSupportedScalar(ITypeSymbol type)
    {
        if (IsNullableValueType(type))
        {
            type = ((INamedTypeSymbol)type).TypeArguments[0];
        }

        if (type.TypeKind == TypeKind.Enum || BaunSymbols.IsEnumeration(type))
        {
            return true;
        }

        switch (type.SpecialType)
        {
            case SpecialType.System_String:
            case SpecialType.System_Boolean:
            case SpecialType.System_Char:
            case SpecialType.System_SByte:
            case SpecialType.System_Byte:
            case SpecialType.System_Int16:
            case SpecialType.System_UInt16:
            case SpecialType.System_Int32:
            case SpecialType.System_UInt32:
            case SpecialType.System_Int64:
            case SpecialType.System_UInt64:
            case SpecialType.System_Single:
            case SpecialType.System_Double:
            case SpecialType.System_Decimal:
                return true;
        }

        return type is INamedTypeSymbol { ContainingType: null } named
               && named.ContainingNamespace.ToDisplayString() switch
               {
                   "System" => named.Name is "Guid" or "Uri" or "TimeSpan",
                   "Baun" => named.Name is "AbsolutePath",
                   "Baun.Tools.DotNet" => named.Name is "Solution" or "Project",
                   _ => false,
               };
    }

    private static bool IsEntryPoint(SyntaxNode node) =>
        node is GlobalStatementSyntax
        || node is MethodDeclarationSyntax { Identifier.ValueText: "Main" } method && method.Modifiers.Any(SyntaxKind.StaticKeyword);

    private static bool IsStepPropertyCandidate(SyntaxNode node) =>
        node is PropertyDeclarationSyntax property
        && GetSimpleName(property.Type) == "Step";

    private static bool IsStepMethodCandidate(SyntaxNode node) =>
        node is MethodDeclarationSyntax method
        && GetSimpleName(method.ReturnType) == "Step";

    /// <summary>
    /// Returns an instance method that returns a <c>Step</c>, which baun reports because steps are properties.
    /// </summary>
    private static StepMethod? GetStepMethod(GeneratorSyntaxContext context, System.Threading.CancellationToken cancellationToken) =>
        context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken) is IMethodSymbol { IsStatic: false } method
        && IsBaunStep(method.ReturnType)
        && method.ContainingType is { TypeKind: TypeKind.Class }
            ? new StepMethod(method.Name, LocationInfo.From(method.Locations.FirstOrDefault()))
            : null;

    /// <summary>
    /// Returns a static property of type <c>Step</c>, which baun reports because steps are instance properties.
    /// </summary>
    private static StaticStep? GetStaticStep(GeneratorSyntaxContext context, System.Threading.CancellationToken cancellationToken) =>
        context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken) is IPropertySymbol { IsStatic: true } property
        && IsBaunStep(property.Type)
        && property.ContainingType is { TypeKind: TypeKind.Class }
            ? new StaticStep(property.Name, LocationInfo.From(property.Locations.FirstOrDefault()))
            : null;

    private static string? GetSimpleName(TypeSyntax type) => type switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax aliasQualified => aliasQualified.Name.Identifier.ValueText,
        _ => null,
    };

    private static StepProperty? GetStepProperty(GeneratorSyntaxContext context, System.Threading.CancellationToken cancellationToken) =>
        context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken) is IPropertySymbol property
        && IsStepProperty(property)
        && property.ContainingType is { TypeKind: TypeKind.Class } type
            ? new StepProperty(
                TypeKey: type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                PropertyName: property.Name,
                PropertyLocation: LocationInfo.From(property.Locations.FirstOrDefault()))
            : null;

    private static bool IsStepProperty(IPropertySymbol property) =>
        !property.IsStatic && property.GetMethod is not null && IsBaunStep(property.Type);

    private static bool IsOwnerCandidate(SyntaxNode node) =>
        node is ClassDeclarationSyntax declaration
        && (declaration.AttributeLists.Count > 0
            || declaration.Members.Any(member => member is PropertyDeclarationSyntax property && GetSimpleName(property.Type) == "Step"));

    /// <summary>
    /// Returns the build class or module that <paramref name="context"/> declares, that is a class with steps, marked with
    /// <c>[Module]</c> or with <c>[Uses&lt;T&gt;]</c>, with what its <c>[Uses]</c>, <c>[Entry]</c> and <c>[Link]</c>
    /// attributes refer to.
    /// </summary>
    private static OwnerInfo? GetOwner(GeneratorSyntaxContext context, System.Threading.CancellationToken cancellationToken)
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken) is not INamedTypeSymbol { TypeKind: TypeKind.Class } type)
        {
            return null;
        }

        var moduleAttribute = type.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "ModuleAttribute"));
        var uses = GetUses(type).ToList();
        var stepNames = GetStepNames(type);

        if (moduleAttribute is null && uses.Count == 0 && stepNames.Count == 0)
        {
            return null;
        }

        var compilation = context.SemanticModel.Compilation;
        var isModule = moduleAttribute is not null;
        var typeLocation = LocationInfo.From(type.Locations.FirstOrDefault());
        var diagnostics = new List<DiagnosticInfo>();

        var modulePrefix = moduleAttribute is null ? null : GetNamedString(moduleAttribute, "Prefix");

        if (modulePrefix is not null && !IsValidPrefix(modulePrefix))
        {
            diagnostics.Add(Report(InvalidPrefix, moduleAttribute!, cancellationToken, modulePrefix));
        }

        var useInfos = new List<UseInfo>();

        foreach (var (module, attribute, prefix) in uses)
        {
            if (!IsModule(module))
            {
                diagnostics.Add(Report(UsesTypeIsNotAModule, attribute, cancellationToken, module.Name));
                continue;
            }

            if (prefix is not null && !IsValidPrefix(prefix))
            {
                diagnostics.Add(Report(InvalidPrefix, attribute, cancellationToken, prefix));
            }

            var key = module.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            // The first [Uses] of a module counts, as at run time.
            if (useInfos.Any(use => use.TypeKey == key))
            {
                continue;
            }

            var property = GetNamedString(attribute, "Property") ?? module.Name;
            var conflict = !SyntaxFacts.IsValidIdentifier(property) ? "it isn't a valid name"
                : property == type.Name ? "it's the name of the class"
                : useInfos.FirstOrDefault(use => use.PropertyName == property) is { } other ? $"the module '{other.TypeKey.Replace("global::", string.Empty)}' has a property of the same name"
                : !type.GetMembers(property).IsEmpty || System.Array.IndexOf(GeneratedMemberNames, property) >= 0 ? "the class has a member of the same name"
                : null;

            if (conflict is not null)
            {
                diagnostics.Add(Report(ModulePropertyConflicts, attribute, cancellationToken, property, module.Name, conflict));
                continue;
            }

            useInfos.Add(new UseInfo(key, property, prefix));
        }

        var modules = GetModules(type);

        if (!isModule)
        {
            ReportPrefixConflicts(modules, typeLocation, diagnostics);
            ReportParameterConflicts(type, modules, typeLocation, diagnostics);
        }

        EntryInfo? entry = null;
        var entryAttribute = type.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "EntryAttribute"));

        if (entryAttribute is not null)
        {
            if (isModule)
            {
                diagnostics.Add(Report(EntryOnModule, entryAttribute, cancellationToken, type.Name));
            }
            else
            {
                entry = ResolveEntry(entryAttribute, type, stepNames, modules, compilation, diagnostics, cancellationToken);
            }
        }

        var links = GetLinks(type, modules, compilation, diagnostics, cancellationToken);

        return new OwnerInfo(
            TypeKey: type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            Namespace: type.ContainingNamespace.IsGlobalNamespace ? null : type.ContainingNamespace.ToDisplayString(),
            TypeName: type.Name,
            IsModule: isModule,
            ModulePrefix: modulePrefix,
            IsPartial: type.DeclaringSyntaxReferences.All(reference =>
                reference.GetSyntax(cancellationToken) is TypeDeclarationSyntax declaration
                && declaration.Modifiers.Any(SyntaxKind.PartialKeyword)),
            IsSupported: type.ContainingType is null && !type.IsGenericType,
            HasRootDirectory: !type.GetMembers(RootDirectoryName).IsEmpty,
            HasTempDirectory: !type.GetMembers(TempDirectoryName).IsEmpty,
            HasIsLocalBuild: !type.GetMembers(IsLocalBuildName).IsEmpty,
            HasIsCIBuild: !type.GetMembers(IsCIBuildName).IsEmpty,
            Uses: useInfos.ToImmutableArray(),
            Entry: entry,
            Links: links,
            Diagnostics: diagnostics.ToImmutableArray(),
            TypeLocation: typeLocation);
    }

    /// <summary>
    /// Returns the modules of the <c>[Uses&lt;T&gt;]</c> attributes of <paramref name="type"/>, with their prefixes.
    /// </summary>
    private static IEnumerable<(INamedTypeSymbol Module, AttributeData Attribute, string? Prefix)> GetUses(INamedTypeSymbol type)
    {
        foreach (var attribute in type.GetAttributes())
        {
            if (attribute.AttributeClass is { Name: "UsesAttribute", Arity: 1 } attributeClass
                && BaunSymbols.IsInBaunNamespace(attributeClass)
                && attributeClass.TypeArguments[0] is INamedTypeSymbol { TypeKind: not TypeKind.Error } module)
            {
                yield return (module, attribute, GetNamedString(attribute, "Prefix"));
            }
        }
    }

    /// <summary>
    /// Returns the modules <paramref name="owner"/> uses, directly or through other modules, in the order baun finds them
    /// at run time, with the prefixes they're given.
    /// </summary>
    private static List<ModuleNode> GetModules(INamedTypeSymbol owner)
    {
        var nodes = new List<ModuleNode>();
        var byType = new Dictionary<INamedTypeSymbol, ModuleNode>(SymbolEqualityComparer.Default);
        var pending = new Queue<INamedTypeSymbol>();
        pending.Enqueue(owner);

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            var isOwner = SymbolEqualityComparer.Default.Equals(current, owner);

            foreach (var (module, _, prefix) in GetUses(current))
            {
                if (!IsModule(module) || SymbolEqualityComparer.Default.Equals(module, owner))
                {
                    continue;
                }

                if (!byType.TryGetValue(module, out var node))
                {
                    node = new ModuleNode(module);
                    byType.Add(module, node);
                    nodes.Add(node);
                    pending.Enqueue(module);
                }

                if (prefix is null)
                {
                    continue;
                }

                if (isOwner)
                {
                    node.OwnerPrefix ??= prefix;
                }
                else
                {
                    node.ModulePrefixes.Add(prefix);
                }
            }
        }

        return nodes;
    }

    private static void ReportPrefixConflicts(List<ModuleNode> modules, LocationInfo? location, List<DiagnosticInfo> diagnostics)
    {
        foreach (var group in modules.GroupBy(module => module.Prefix, System.StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
        {
            diagnostics.Add(new DiagnosticInfo(
                DuplicatePrefix,
                location,
                ImmutableArray.Create(group.Key, string.Join(", ", group.Select(module => module.Type.Name)))));
        }

        foreach (var module in modules.Where(module => module.OwnerPrefix is null && module.ModulePrefixes.Distinct().Count() > 1))
        {
            diagnostics.Add(new DiagnosticInfo(
                ConflictingPrefixes,
                location,
                ImmutableArray.Create(module.Type.Name, string.Join(", ", module.ModulePrefixes.Distinct()), module.Prefix)));
        }
    }

    /// <summary>
    /// Reports module parameters whose names match a parameter of the build class, of another module or a built-in
    /// option. Names ignore the '.' of a module parameter, so <c>MyModule.ApiKey</c> and a build parameter
    /// <c>MyModuleApiKey</c> are both set by <c>--mymodule-api-key</c> and <c>MYMODULE_API_KEY</c>. Two parameters of the
    /// build class are reported by <see cref="GetValidParameters"/>, and two of the same module when the module compiles.
    /// </summary>
    private static void ReportParameterConflicts(INamedTypeSymbol type, List<ModuleNode> modules, LocationInfo? typeLocation, List<DiagnosticInfo> diagnostics)
    {
        var parameters = new List<(string Name, string Key, LocationInfo? Location, bool IsModule)>();

        foreach (var member in type.GetMembers())
        {
            if (member is (IFieldSymbol or IPropertySymbol) and { IsStatic: false }
                && member.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "ParameterAttribute")) is { } attribute
                && GetParameterName(member, attribute) is var name
                && name.IndexOf('.') < 0)
            {
                parameters.Add((member.Name, Normalize(name), LocationInfo.From(member.Locations.FirstOrDefault()), false));
            }
        }

        foreach (var module in modules)
        {
            foreach (var (name, _) in GetModuleMembers(module.Type).Parameters)
            {
                var fullName = $"{module.Prefix}.{name}";
                var key = Normalize(fullName);
                parameters.Add((fullName, key, typeLocation, true));

                var option = System.Array.IndexOf(ReservedParameterNames, key) >= 0 ? $"the built-in option '--{key.ToLowerInvariant()}'"
                    : IsBuiltInOption(key) ? $"the built-in option '--baun-{key.Substring(OptionPrefix.Length).ToLowerInvariant()}'"
                    : HideableOptions.TryGetValue(key, out var hidden) ? $"the built-in option '--{hidden}'"
                    : null;

                if (option is not null)
                {
                    diagnostics.Add(new DiagnosticInfo(ParameterNameConflicts, typeLocation, ImmutableArray.Create(fullName, option)));
                }
            }
        }

        foreach (var group in parameters.GroupBy(parameter => parameter.Key).Where(group => group.Count() > 1 && group.Any(parameter => parameter.IsModule)))
        {
            // Reported on the parameter of the build class, which can be renamed, or else on the build class.
            var first = group.OrderBy(parameter => parameter.IsModule).First();
            var others = string.Join(", ", group.Where(parameter => parameter.IsModule && parameter != first).Select(parameter => $"'{parameter.Name}'"));

            diagnostics.Add(new DiagnosticInfo(
                ParameterNameConflicts,
                first.Location,
                ImmutableArray.Create(first.Name, $"the module parameter {others}, which is set by the same option and environment variable")));
        }
    }


    /// <summary>
    /// Returns whether a normalized name is a built-in option with the prefix <c>--baun-</c>, such as <c>BAUNPLAN</c>.
    /// </summary>
    private static bool IsBuiltInOption(string key) =>
        key.StartsWith(OptionPrefix, System.StringComparison.Ordinal)
        && key.Substring(OptionPrefix.Length) is var option
        && (System.Array.IndexOf(ReservedParameterNames, option) >= 0 || HideableOptions.ContainsKey(option));
    private static EntryInfo? ResolveEntry(
        AttributeData attribute,
        INamedTypeSymbol type,
        List<string> stepNames,
        List<ModuleNode> modules,
        Compilation compilation,
        List<DiagnosticInfo> diagnostics,
        System.Threading.CancellationToken cancellationToken)
    {
        var syntax = attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) as AttributeSyntax;
        var expression = syntax?.ArgumentList?.Arguments.FirstOrDefault()?.Expression;
        var text = attribute.ConstructorArguments.FirstOrDefault().Value as string;

        // A nameof of a name that doesn't exist, such as nameof(Tset), is already a compiler error, so baun doesn't report
        // it a second time.
        if (ResolveReference(expression, text, type, stepNames, modules, isStep: true, compilation, cancellationToken) is not { } reference)
        {
            return null;
        }

        if (reference.Error is not null)
        {
            diagnostics.Add(new DiagnosticInfo(EntryIsNotAStep, LocationInfo.From(syntax?.GetLocation()), ImmutableArray.Create(type.Name, reference.Display)));
            return null;
        }

        return new EntryInfo(reference.Name, reference.Module?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
    }

    /// <summary>
    /// Returns the module parameters each parameter of <paramref name="type"/> passes its value to with <c>[Link]</c>.
    /// </summary>
    private static ImmutableArray<LinkInfo> GetLinks(
        INamedTypeSymbol type,
        List<ModuleNode> modules,
        Compilation compilation,
        List<DiagnosticInfo> diagnostics,
        System.Threading.CancellationToken cancellationToken)
    {
        var links = new List<LinkInfo>();

        foreach (var member in type.GetMembers().Where(member => member is IFieldSymbol or IPropertySymbol))
        {
            var linkAttributes = member.GetAttributes().Where(attribute => IsBaunAttribute(attribute.AttributeClass, "LinkAttribute")).ToList();

            if (linkAttributes.Count == 0)
            {
                continue;
            }

            var memberType = member is IFieldSymbol field ? field.Type : ((IPropertySymbol)member).Type;
            var isParameter = member.GetAttributes().Any(attribute => IsBaunAttribute(attribute.AttributeClass, "ParameterAttribute"));
            var targets = new List<LinkTarget>();

            foreach (var attribute in linkAttributes)
            {
                var syntax = attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) as AttributeSyntax;

                if (!isParameter)
                {
                    diagnostics.Add(new DiagnosticInfo(LinkTargetNotFound, LocationInfo.From(syntax?.GetLocation()), ImmutableArray.Create(member.Name, "a module parameter", "it isn't marked with [Parameter]")));
                    continue;
                }

                var values = attribute.ConstructorArguments.FirstOrDefault() is { Kind: TypedConstantKind.Array } array
                    ? array.Values.Select(value => value.Value as string).ToList()
                    : [];
                var arguments = syntax?.ArgumentList?.Arguments ?? default;

                // The syntax of each value is known when they're passed one by one, not as an array.
                var isExpanded = arguments.Count == values.Count;

                for (var i = 0; i < values.Count; i++)
                {
                    var argument = isExpanded ? arguments[i] : null;
                    var location = LocationInfo.From(((SyntaxNode?)argument ?? syntax)?.GetLocation());

                    if (ResolveReference(argument?.Expression, values[i], type, [], modules, isStep: false, compilation, cancellationToken) is not { } reference)
                    {
                        continue;
                    }

                    var error = reference.Error;

                    var typeName = memberType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

                    if (error is null && reference.MemberType is { } targetType && targetType != typeName)
                    {
                        error = $"its type '{targetType.Replace("global::", string.Empty)}' differs from '{typeName.Replace("global::", string.Empty)}'";
                    }

                    var target = new LinkTarget(reference.Module?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ?? string.Empty, reference.Name);

                    if (error is null && targets.Contains(target))
                    {
                        error = "it's linked more than once";
                    }

                    if (error is not null)
                    {
                        diagnostics.Add(new DiagnosticInfo(LinkTargetNotFound, location, ImmutableArray.Create(member.Name, reference.Display, error)));
                        continue;
                    }

                    targets.Add(target);
                }
            }

            if (targets.Count > 0)
            {
                links.Add(new LinkInfo(member.Name, targets.ToImmutableArray()));
            }
        }

        return links.ToImmutableArray();
    }

    /// <summary>
    /// Resolves what an <c>[Entry]</c> (<paramref name="isStep"/>) or a <c>[Link]</c> names: a <c>nameof</c>, such as
    /// <c>nameof(DotNetSteps.Test)</c>, or a full name, such as <c>"DotNet.Test"</c>. Returns <see langword="null"/>
    /// for a <c>nameof</c> the compiler reports.
    /// </summary>
    private static Reference? ResolveReference(
        ExpressionSyntax? expression,
        string? text,
        INamedTypeSymbol owner,
        List<string> stepNames,
        List<ModuleNode> modules,
        bool isStep,
        Compilation compilation,
        System.Threading.CancellationToken cancellationToken)
    {
        var kind = isStep ? "step" : "parameter";

        if (expression is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } invocation
            && invocation.ArgumentList.Arguments.Count == 1)
        {
            var info = compilation.GetSemanticModel(invocation.SyntaxTree).GetSymbolInfo(invocation.ArgumentList.Arguments[0].Expression, cancellationToken);

            if ((info.Symbol ?? info.CandidateSymbols.FirstOrDefault()) is not { } symbol)
            {
                return null;
            }

            var containing = symbol.ContainingType;
            var isOwn = SymbolEqualityComparer.Default.Equals(containing, owner);
            var display = isOwn || containing is null ? symbol.Name : $"{containing.Name}.{symbol.Name}";

            if (!TryGetReferenceTarget(symbol, isStep, out var name, out var memberType))
            {
                return new Reference(null, symbol.Name, null, display, $"'{display}' is not a {kind}");
            }

            if (isStep && isOwn)
            {
                return new Reference(null, name, null, display, null);
            }

            if (modules.FirstOrDefault(module => SymbolEqualityComparer.Default.Equals(module.Type, containing)) is { } node)
            {
                return new Reference(node.Type, name, memberType?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), display, null);
            }

            return new Reference(null, name, null, display, containing is not null && IsModule(containing)
                ? $"the module '{containing.Name}' isn't used"
                : $"'{display}' is not a {kind} of a module");
        }

        if (text is null)
        {
            return null;
        }

        var dot = text.IndexOf('.');

        if (dot < 0)
        {
            if (isStep && stepNames.FirstOrDefault(step => string.Equals(step, text, System.StringComparison.OrdinalIgnoreCase)) is { } step)
            {
                return new Reference(null, step, null, text, null);
            }

            // Like on the command line, a module parameter can be named without the '.', such as "DotNetConfiguration".
            if (!isStep)
            {
                foreach (var module in modules)
                {
                    if (GetModuleMembers(module.Type).Parameters.FirstOrDefault(parameter => Normalize(module.Prefix + parameter.Name) == Normalize(text)) is { Name: not null } match)
                    {
                        return new Reference(module.Type, match.Name, match.Type, text, null);
                    }
                }
            }

            return new Reference(null, text, null, text, isStep ? $"'{text}' is not a step" : "no used module has this parameter");
        }

        var prefix = text.Substring(0, dot);
        var memberName = text.Substring(dot + 1);

        if (modules.FirstOrDefault(module => string.Equals(module.Prefix, prefix, System.StringComparison.OrdinalIgnoreCase)) is not { } target)
        {
            return new Reference(null, memberName, null, text, $"no used module has the prefix '{prefix}'");
        }

        var (moduleSteps, moduleParameters) = GetModuleMembers(target.Type);

        if (isStep && moduleSteps.FirstOrDefault(step => string.Equals(step, memberName, System.StringComparison.OrdinalIgnoreCase)) is { } moduleStep)
        {
            return new Reference(target.Type, moduleStep, null, text, null);
        }

        if (!isStep && moduleParameters.FirstOrDefault(parameter => Normalize(parameter.Name) == Normalize(memberName)) is { Name: not null } moduleParameter)
        {
            return new Reference(target.Type, moduleParameter.Name, moduleParameter.Type, text, null);
        }

        return new Reference(target.Type, memberName, null, text, $"the module '{target.Type.Name}' has no {kind} '{memberName}'");
    }

    /// <summary>
    /// Returns the steps and parameters of a module, with the fully qualified types of the parameters. The private members
    /// of a module in a referenced assembly aren't visible, so they're read from the <c>[BaunModuleMembers]</c> attribute
    /// baun added to it when it was compiled.
    /// </summary>
    private static (List<string> Steps, List<(string Name, string Type)> Parameters) GetModuleMembers(INamedTypeSymbol module)
    {
        var members = module.Locations.Any(location => location.IsInSource)
            ? null
            : module.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, ModuleMembersAttributeName));

        if (members is { ConstructorArguments.Length: 3 }
            && members.ConstructorArguments.All(argument => argument.Kind == TypedConstantKind.Array))
        {
            var steps = members.ConstructorArguments[0].Values;
            var names = members.ConstructorArguments[1].Values;
            var types = members.ConstructorArguments[2].Values;

            return (
                steps.Select(value => value.Value as string).OfType<string>().ToList(),
                names.Zip(types, (name, type) => (Name: name.Value as string ?? string.Empty, Type: type.Value as string ?? string.Empty)).ToList());
        }

        return (
            GetStepNames(module),
            GetParameterMembers(module).Select(parameter => (parameter.Name, parameter.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))).ToList());
    }

    private static bool TryGetReferenceTarget(ISymbol symbol, bool isStep, out string name, out ITypeSymbol? memberType)
    {
        name = symbol.Name;
        memberType = null;

        if (isStep)
        {
            return symbol is IPropertySymbol property && IsStepProperty(property);
        }

        if (symbol is not (IFieldSymbol or IPropertySymbol)
            || symbol.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "ParameterAttribute")) is not { } parameter)
        {
            return false;
        }

        name = GetParameterName(symbol, parameter);
        memberType = symbol is IFieldSymbol field ? field.Type : ((IPropertySymbol)symbol).Type;
        return true;
    }

    private static List<string> GetStepNames(INamedTypeSymbol type) =>
        type.GetMembers().OfType<IPropertySymbol>().Where(IsStepProperty).Select(property => property.Name).ToList();

    private static IEnumerable<(string Name, ITypeSymbol Type)> GetParameterMembers(INamedTypeSymbol type)
    {
        foreach (var member in type.GetMembers())
        {
            if (member is (IFieldSymbol or IPropertySymbol) and { IsStatic: false }
                && member.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "ParameterAttribute")) is { } parameter)
            {
                yield return (GetParameterName(member, parameter), member is IFieldSymbol field ? field.Type : ((IPropertySymbol)member).Type);
            }
        }
    }

    private static string GetParameterName(ISymbol member, AttributeData parameter) =>
        GetNamedString(parameter, "Name") is { } name && !string.IsNullOrWhiteSpace(name) ? name : member.Name;

    private static bool IsModule(INamedTypeSymbol type) =>
        type.GetAttributes().Any(attribute => IsBaunAttribute(attribute.AttributeClass, "ModuleAttribute"));

    private static string? GetModulePrefix(INamedTypeSymbol type) =>
        type.GetAttributes().FirstOrDefault(attribute => IsBaunAttribute(attribute.AttributeClass, "ModuleAttribute")) is { } attribute
            ? GetNamedString(attribute, "Prefix")
            : null;

    private static bool IsValidPrefix(string prefix) => prefix.Length > 0 && prefix.All(char.IsLetterOrDigit);

    private static string? GetNamedString(AttributeData attribute, string name) =>
        attribute.NamedArguments.FirstOrDefault(argument => argument.Key == name).Value.Value as string;

    private static DiagnosticInfo Report(DiagnosticDescriptor descriptor, AttributeData attribute, System.Threading.CancellationToken cancellationToken, params string[] arguments) =>
        new(descriptor, LocationInfo.From(attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()), arguments.ToImmutableArray());

    private static bool IsBaunStep(ITypeSymbol type) =>
        type is INamedTypeSymbol { Name: "Step", TypeKind: TypeKind.Delegate } named
        && BaunSymbols.IsInBaunNamespace(named);

    private static bool IsBaunAttribute(INamedTypeSymbol? type, string name) =>
        type is { Arity: 0 } && type.Name == name && BaunSymbols.IsInBaunNamespace(type);

    private static void Generate(
        SourceProductionContext context,
        ImmutableArray<StepProperty> steps,
        ImmutableArray<OwnerInfo> owners,
        ImmutableArray<ParameterMember> parameters,
        bool needsEntryPoint)
    {
        var buildClasses = new List<OwnerInfo>();

        // A partial class is found once for each of its declarations.
        var types = owners.GroupBy(owner => owner.TypeKey).Select(group => group.First()).ToList();
        var typeKeys = new HashSet<string>(types.Select(type => type.TypeKey));
        var stepsByType = steps.GroupBy(step => step.TypeKey).ToDictionary(group => group.Key, group => group.ToList());
        var parametersByType = parameters.GroupBy(parameter => parameter.TypeKey).ToDictionary(group => group.Key, group => group.ToList());

        foreach (var parameter in parameters.Where(parameter => !typeKeys.Contains(parameter.TypeKey)))
        {
            context.ReportDiagnostic(Diagnostic.Create(ParameterNotInBuildClass, parameter.Location?.ToLocation(), parameter.MemberName, parameter.TypeName));
        }

        foreach (var type in types)
        {
            if (!type.IsSupported || !type.IsPartial)
            {
                var descriptor = type.IsModule ? ModuleClassNotSupported : type.IsSupported ? BuildClassMustBePartial : BuildClassNotSupported;
                context.ReportDiagnostic(Diagnostic.Create(descriptor, type.TypeLocation?.ToLocation(), type.TypeName));
                continue;
            }

            foreach (var diagnostic in type.Diagnostics)
            {
                context.ReportDiagnostic(diagnostic.ToDiagnostic());
            }

            var typeSteps = stepsByType.TryGetValue(type.TypeKey, out var found) ? found : new List<StepProperty>();
            var stepNames = typeSteps.Select(step => step.PropertyName).Distinct().ToList();

            foreach (var clash in stepNames.GroupBy(name => name, System.StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    StepNamesDifferOnlyInCase,
                    type.TypeLocation?.ToLocation(),
                    type.TypeName,
                    string.Join(", ", clash)));
            }

            // The steps of a module are named with its prefix, so they can't be named like a command.
            foreach (var step in typeSteps.Where(_ => !type.IsModule).GroupBy(step => step.PropertyName).Select(group => group.First()))
            {
                var command = CliCommands.FirstOrDefault(command => string.Equals(command, step.PropertyName, System.StringComparison.OrdinalIgnoreCase));

                if (command is not null)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        StepNameIsCliCommand,
                        step.PropertyLocation?.ToLocation() ?? type.TypeLocation?.ToLocation(),
                        step.PropertyName,
                        command));
                }
            }

            var registrations = stepNames
                .Select(name => (Name: name, IsEntry: type.Entry is { ModuleTypeKey: null } entry && entry.StepName == name))
                .ToList();

            var hintName = type.TypeKey.Replace("global::", string.Empty).Replace('<', '_').Replace('>', '_') + ".Steps.g.cs";

            var validParameters = GetValidParameters(
                context,
                parametersByType.TryGetValue(type.TypeKey, out var typeParameters) ? typeParameters : new List<ParameterMember>(),
                type.IsModule);

            context.AddSource(hintName, SourceText.From(GenerateSource(type, registrations, validParameters), Encoding.UTF8));

            if (!type.IsModule)
            {
                buildClasses.Add(type);
            }
        }

        if (!needsEntryPoint || buildClasses.Count == 0)
        {
            return;
        }

        if (buildClasses.Count > 1)
        {
            foreach (var buildClass in buildClasses)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    MultipleBuildClasses,
                    buildClass.TypeLocation?.ToLocation(),
                    string.Join(", ", buildClasses.Select(type => type.TypeName)),
                    buildClass.TypeName));
            }

            return;
        }

        context.AddSource("BaunEntryPoint.g.cs", SourceText.From(GenerateEntryPoint(buildClasses[0]), Encoding.UTF8));
    }

    /// <summary>
    /// Reports parameters baun can't set or whose names conflict, and returns the others in declaration order. The
    /// parameters of a module are named with its prefix, so they can't conflict with the built-in options.
    /// </summary>
    private static List<ParameterMember> GetValidParameters(SourceProductionContext context, List<ParameterMember> parameters, bool isModule)
    {
        var valid = new List<ParameterMember>();
        var names = new Dictionary<string, ParameterMember>();

        foreach (var parameter in parameters)
        {
            var location = parameter.Location?.ToLocation();

            if (!parameter.IsWritable)
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterMustBeWritable, location, parameter.MemberName));
                continue;
            }

            if (!parameter.IsTypeSupported)
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterTypeNotSupported, location, parameter.MemberName, parameter.TypeDisplayName));
                continue;
            }

            if (parameter.Name.IndexOf('.') >= 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterNameConflicts, location, parameter.MemberName, "the '.' that separates the prefix of a module parameter, such as 'DotNet.Configuration'"));
                continue;
            }

            var normalized = Normalize(parameter.Name);

            if (!isModule && System.Array.IndexOf(ReservedParameterNames, normalized) >= 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterNameConflicts, location, parameter.MemberName, $"the built-in option '--{parameter.Name.ToLowerInvariant()}'"));
                continue;
            }

            if (!isModule && normalized.StartsWith(OptionPrefix, System.StringComparison.Ordinal))
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterNameConflicts, location, parameter.MemberName, "the prefix '--baun-' of the built-in options"));
                continue;
            }

            if (!isModule && HideableOptions.TryGetValue(normalized, out var option))
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterHidesOption, location, parameter.MemberName, option));
            }

            if (names.TryGetValue(normalized, out var other))
            {
                context.ReportDiagnostic(Diagnostic.Create(ParameterNameConflicts, location, parameter.MemberName, $"the parameter '{other.MemberName}'"));
                continue;
            }

            names.Add(normalized, parameter);
            valid.Add(parameter);
        }

        return valid;
    }

    /// <summary>
    /// Returns <paramref name="name"/> without '-', '_' and '.', in upper case, as baun matches parameter names at run time.
    /// </summary>
    private static string Normalize(string name)
    {
        var builder = new StringBuilder(name.Length);

        foreach (var c in name)
        {
            if (c != '-' && c != '_' && c != '.')
            {
                builder.Append(char.ToUpperInvariant(c));
            }
        }

        return builder.ToString();
    }

    private static string GenerateEntryPoint(OwnerInfo buildClass) => $$"""
        // <auto-generated/>
        #nullable enable

        /// <summary>
        /// Runs the build. Added by baun because the build has no top-level statements and no Main method.
        /// </summary>
        internal static class BaunEntryPoint
        {
            private static global::System.Threading.Tasks.Task Main() =>
                global::Baun.BaunBuild.RunAsync<{{buildClass.TypeKey}}>();
        }

        """;

    private static string GenerateSource(OwnerInfo type, IReadOnlyList<(string Name, bool IsEntry)> steps, IReadOnlyList<ParameterMember> parameters)
    {
        var source = new StringBuilder();

        source.AppendLine("// <auto-generated/>");
        source.AppendLine("#nullable enable");
        source.AppendLine();

        if (type.Namespace is not null)
        {
            source.AppendLine($"namespace {type.Namespace};");
            source.AppendLine();
        }

        if (type.IsModule)
        {
            static string Strings(IEnumerable<string> values) =>
                $"new string[] {{ {string.Join(", ", values.Select(value => SymbolDisplay.FormatLiteral(value, quote: true)))} }}";

            source.AppendLine(
                $"[global::Baun.BaunModuleMembers({Strings(steps.Select(step => step.Name))}, {Strings(parameters.Select(parameter => parameter.Name))}, {Strings(parameters.Select(parameter => parameter.Type))})]");
        }

        source.AppendLine($"partial class {type.TypeName} : global::Baun.{(type.IsModule ? "IBaunModule" : "IBaunBuild")}");
        source.AppendLine("{");

        if (!type.HasRootDirectory)
        {
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Gets the root directory of the repository: the nearest folder, from the current directory up through its");
            source.AppendLine("    /// parents, that contains a <c>.baun</c> folder. Without one, it's the current directory.");
            source.AppendLine("    /// </summary>");
            source.AppendLine($"    private static global::Baun.AbsolutePath {RootDirectoryName} => global::Baun.BaunBuild.RootDirectory;");
            source.AppendLine();
        }

        if (!type.HasTempDirectory)
        {
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Gets the temp directory of baun: <c>.baun/temp</c> in the root directory, or the folder <c>baun</c> in the temp");
            source.AppendLine("    /// directory of the system without a <c>.baun</c> folder. It's created if it doesn't exist.");
            source.AppendLine("    /// </summary>");
            source.AppendLine($"    private static global::Baun.AbsolutePath {TempDirectoryName} => global::Baun.BaunBuild.TempDirectory;");
            source.AppendLine();
        }

        if (!type.HasIsLocalBuild)
        {
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Gets whether the build runs locally rather than on a CI provider:");
            source.AppendLine("    /// <see cref=\"global::Baun.CI.CIProvider.IsRunning\"/> is <see langword=\"false\"/>.");
            source.AppendLine("    /// </summary>");
            source.AppendLine($"    private static bool {IsLocalBuildName} => !global::Baun.CI.CIProvider.IsRunning;");
            source.AppendLine();
        }

        if (!type.HasIsCIBuild)
        {
            source.AppendLine("    /// <summary>");
            source.AppendLine("    /// Gets whether the build runs on a CI provider: <see cref=\"global::Baun.CI.CIProvider.IsRunning\"/>.");
            source.AppendLine("    /// </summary>");
            source.AppendLine($"    private static bool {IsCIBuildName} => global::Baun.CI.CIProvider.IsRunning;");
            source.AppendLine();
        }

        foreach (var use in type.Uses)
        {
            source.AppendLine($"    private {use.TypeKey} {ModuleFieldPrefix}{use.PropertyName} = null!;");
            source.AppendLine();
            source.AppendLine("    /// <summary>");
            source.AppendLine($"    /// Gets the module <see cref=\"{use.TypeKey}\"/>, which baun creates once for the run.");
            source.AppendLine("    /// </summary>");
            source.AppendLine($"    private {use.TypeKey} {use.PropertyName} => this.{ModuleFieldPrefix}{use.PropertyName};");
            source.AppendLine();
        }

        if (type.IsModule && type.ModulePrefix is not null)
        {
            source.AppendLine($"    string? global::Baun.IBaunModule.Prefix => {SymbolDisplay.FormatLiteral(type.ModulePrefix, quote: true)};");
            source.AppendLine();
        }

        if (type.Entry is { ModuleTypeKey: { } entryModule } entry)
        {
            source.AppendLine($"    global::Baun.BaunEntry? global::Baun.IBaunBuild.Entry => new global::Baun.BaunEntry(typeof({entryModule}), {SymbolDisplay.FormatLiteral(entry.StepName, quote: true)});");
            source.AppendLine();
        }

        source.AppendLine("    global::System.Collections.Generic.IReadOnlyList<global::Baun.BaunStep> global::Baun.IBaunModule.GetSteps() =>");
        source.AppendLine("        new global::Baun.BaunStep[]");
        source.AppendLine("        {");

        foreach (var (name, isEntry) in steps)
        {
            var entryArgument = isEntry ? ", IsEntry: true" : string.Empty;
            source.AppendLine($"            new global::Baun.BaunStep(\"{name}\", {name}{entryArgument}),");
        }

        source.AppendLine("        };");
        source.AppendLine();
        source.AppendLine("    global::System.Collections.Generic.IReadOnlyList<global::Baun.BaunParameter> global::Baun.IBaunModule.GetParameters() =>");
        source.AppendLine("        new global::Baun.BaunParameter[]");
        source.AppendLine("        {");

        foreach (var parameter in parameters)
        {
            var name = SymbolDisplay.FormatLiteral(parameter.Name, quote: true);
            var description = parameter.Description is null ? "null" : SymbolDisplay.FormatLiteral(parameter.Description, quote: true);
            var isRequired = parameter.IsRequired ? "IsRequired: true, " : string.Empty;
            var memberName = SymbolDisplay.FormatLiteral(parameter.MemberName, quote: true);
            // A readonly field can only be assigned in a constructor, so baun writes it through a reference instead.
            var target = parameter.IsReadOnly
                ? $"global::System.Runtime.CompilerServices.Unsafe.AsRef(in this.{parameter.MemberName})"
                : $"this.{parameter.MemberName}";
            var links = type.Links.FirstOrDefault(link => link.MemberName == parameter.MemberName) is { } link
                ? $", Links: new global::Baun.BaunParameterLink[] {{ {string.Join(", ", link.Targets.Select(item => $"new global::Baun.BaunParameterLink(typeof({item.ModuleTypeKey}), {SymbolDisplay.FormatLiteral(item.Parameter, quote: true)})"))} }}, Get: () => this.{parameter.MemberName}"
                : string.Empty;
            source.AppendLine($"            new global::Baun.BaunParameter({name}, typeof({parameter.Type}), {description}, value => {target} = ({parameter.Type})value!, {isRequired}MemberName: {memberName}{links}),");
        }

        source.AppendLine("        };");

        if (type.Uses.Length > 0)
        {
            source.AppendLine();
            source.AppendLine("    global::System.Collections.Generic.IReadOnlyList<global::Baun.BaunModuleSlot> global::Baun.IBaunModule.GetModules() =>");
            source.AppendLine("        new global::Baun.BaunModuleSlot[]");
            source.AppendLine("        {");

            foreach (var use in type.Uses)
            {
                var prefix = use.Prefix is null ? string.Empty : $", {SymbolDisplay.FormatLiteral(use.Prefix, quote: true)}";
                source.AppendLine($"            new global::Baun.BaunModuleSlot(typeof({use.TypeKey}), static () => new {use.TypeKey}(), module => this.{ModuleFieldPrefix}{use.PropertyName} = ({use.TypeKey})module{prefix}),");
            }

            source.AppendLine("        };");
        }

        source.AppendLine("}");

        return source.ToString();
    }

    private sealed record StepProperty(string TypeKey, string PropertyName, LocationInfo? PropertyLocation);

    /// <summary>
    /// A build class or module: a class with steps, marked with <c>[Module]</c> or that uses modules.
    /// </summary>
    private sealed record OwnerInfo(
        string TypeKey,
        string? Namespace,
        string TypeName,
        bool IsModule,
        string? ModulePrefix,
        bool IsPartial,
        bool IsSupported,
        bool HasRootDirectory,
        bool HasTempDirectory,
        bool HasIsLocalBuild,
        bool HasIsCIBuild,
        ImmutableArray<UseInfo> Uses,
        EntryInfo? Entry,
        ImmutableArray<LinkInfo> Links,
        ImmutableArray<DiagnosticInfo> Diagnostics,
        LocationInfo? TypeLocation);

    private sealed record UseInfo(string TypeKey, string PropertyName, string? Prefix);

    /// <summary>
    /// The entry step: a step of the class itself when <paramref name="ModuleTypeKey"/> is <see langword="null"/>.
    /// </summary>
    private sealed record EntryInfo(string StepName, string? ModuleTypeKey);

    private sealed record LinkInfo(string MemberName, ImmutableArray<LinkTarget> Targets);

    private sealed record LinkTarget(string ModuleTypeKey, string Parameter);

    private sealed record DiagnosticInfo(DiagnosticDescriptor Descriptor, LocationInfo? Location, ImmutableArray<string> Arguments)
    {
        public Diagnostic ToDiagnostic() => Diagnostic.Create(Descriptor, Location?.ToLocation(), Arguments.ToArray<object>());
    }

    /// <summary>
    /// What <c>[Entry]</c> or <c>[Link]</c> names: a member of the class itself when <paramref name="Module"/> is
    /// <see langword="null"/>, or why it names nothing when <paramref name="Error"/> is set.
    /// </summary>
    private sealed record Reference(INamedTypeSymbol? Module, string Name, string? MemberType, string Display, string? Error);

    /// <summary>
    /// A module a class uses, directly or through other modules, and the prefixes it's given.
    /// </summary>
    private sealed class ModuleNode(INamedTypeSymbol type)
    {
        public INamedTypeSymbol Type { get; } = type;

        /// <summary>Gets or sets the prefix the class itself gives the module.</summary>
        public string? OwnerPrefix { get; set; }

        /// <summary>Gets the prefixes other modules give the module, in the order they were found.</summary>
        public List<string> ModulePrefixes { get; } = [];

        /// <summary>Gets the prefix the module has at run time.</summary>
        public string Prefix => OwnerPrefix ?? ModulePrefixes.FirstOrDefault() ?? GetModulePrefix(Type) ?? Type.Name;
    }

    private sealed record ParameterMember(
        string TypeKey,
        string TypeName,
        string MemberName,
        string Name,
        string? Description,
        string Type,
        string TypeDisplayName,
        bool IsWritable,
        bool IsReadOnly,
        bool IsRequired,
        bool IsTypeSupported,
        LocationInfo? Location);

    private sealed record StepMethod(string Name, LocationInfo? Location);

    private sealed record StaticStep(string Name, LocationInfo? Location);


    private sealed record LocationInfo(string FilePath, TextSpan TextSpan, LinePositionSpan LineSpan)
    {
        public static LocationInfo? From(Location? location) =>
            location?.SourceTree is null
                ? null
                : new LocationInfo(location.SourceTree.FilePath, location.SourceSpan, location.GetLineSpan().Span);

        public Location ToLocation() => Location.Create(FilePath, TextSpan, LineSpan);
    }
}
