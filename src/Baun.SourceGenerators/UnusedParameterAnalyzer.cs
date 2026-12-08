using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Baun.SourceGenerators;

/// <summary>
/// Reports private parameters that the build's own code never references. The generated code sets every parameter,
/// so the IDE's unused member rules never report one.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnusedParameterAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor ParameterIsNeverUsed = new(
        id: "BAUN023",
        title: "Parameter is never used",
        messageFormat: "The parameter '{0}' is never used",
        category: "Baun",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.Unnecessary);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(ParameterIsNeverUsed);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(compilation =>
        {
            var used = new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default);
            compilation.RegisterSymbolStartAction(type => AnalyzeType(type, used), SymbolKind.NamedType);
        });
    }

    private static void AnalyzeType(SymbolStartAnalysisContext context, ConcurrentDictionary<ISymbol, bool> used)
    {
        // Private members can only be referenced in their type and its nested types, which end before the outermost type.
        var outermost = (INamedTypeSymbol)context.Symbol;

        while (outermost.ContainingType is { } containing)
        {
            outermost = containing;
        }

        var parameters = outermost.GetMembers()
            .Where(member => member is IFieldSymbol or IPropertySymbol
                && member.DeclaredAccessibility == Accessibility.Private
                && member.GetAttributes().Any(attribute => IsBaunAttribute(attribute.AttributeClass, "ParameterAttribute"))
                && !member.GetAttributes().Any(attribute => IsBaunAttribute(attribute.AttributeClass, "LinkAttribute")))
            .ToImmutableArray();

        if (parameters.IsEmpty)
        {
            return;
        }

        context.RegisterOperationAction(
            operation => used.TryAdd(((IMemberReferenceOperation)operation.Operation).Member.OriginalDefinition, true),
            OperationKind.FieldReference,
            OperationKind.PropertyReference);

        if (!SymbolEqualityComparer.Default.Equals(outermost, context.Symbol))
        {
            return;
        }

        context.RegisterSymbolEndAction(end =>
        {
            foreach (var parameter in parameters)
            {
                if (!used.ContainsKey(parameter) && parameter.Locations.FirstOrDefault(location => location.IsInSource) is { } location)
                {
                    end.ReportDiagnostic(Diagnostic.Create(ParameterIsNeverUsed, location, parameter.Name));
                }
            }
        });
    }

    private static bool IsBaunAttribute(INamedTypeSymbol? type, string name) =>
        type is not null && type.Name == name && BaunSymbols.IsInBaunNamespace(type);
}
