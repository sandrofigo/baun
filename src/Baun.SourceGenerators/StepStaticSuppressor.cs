using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Baun.SourceGenerators;

/// <summary>
/// Suppresses CA1822 for steps that don't access instance data, such as <c>Step Clean =&gt; _ =&gt; _</c>. baun
/// requires steps to be instance properties, so they can't be made static.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StepStaticSuppressor : DiagnosticSuppressor
{
    private static readonly SuppressionDescriptor StepMustBeInstanceProperty = new(
        id: "BAUNSPR003",
        suppressedDiagnosticId: "CA1822",
        justification: "baun requires steps to be instance properties");

    public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions { get; } =
        ImmutableArray.Create(StepMustBeInstanceProperty);

    public override void ReportSuppressions(SuppressionAnalysisContext context)
    {
        foreach (var diagnostic in context.ReportedDiagnostics)
        {
            var tree = diagnostic.Location.SourceTree;

            if (tree is null)
            {
                continue;
            }

            var node = tree.GetRoot(context.CancellationToken).FindNode(diagnostic.Location.SourceSpan);

            if (node is not PropertyDeclarationSyntax)
            {
                continue;
            }

            var symbol = context.GetSemanticModel(tree).GetDeclaredSymbol(node, context.CancellationToken);

            if (symbol is IPropertySymbol { Type: INamedTypeSymbol { Name: "Step" } type } && BaunSymbols.IsInBaunNamespace(type))
            {
                context.ReportSuppression(Suppression.Create(StepMustBeInstanceProperty, diagnostic));
            }
        }
    }
}
