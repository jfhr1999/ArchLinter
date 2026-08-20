using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ArchLinter.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class AsyncSuffixAnalizer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "ARCH001";

        private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticId,
        title: "Async method lacks 'Async' suffix",
        messageFormat: "Method '{0}' returns a Task/ValueTask but does not end with 'Async'",
        category: "Architecture Rules",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSymbolAction(AnalyzeMethod, SymbolKind.Method);
        }

        private static void AnalyzeMethod(SymbolAnalysisContext context)
        {
            var methodSymbol = (IMethodSymbol)context.Symbol;

            string returnType = methodSymbol.ReturnType.ToDisplayString();
            bool returnsTask = returnType.StartsWith("System.Threading.Tasks.Task") ||
                               returnType.StartsWith("System.Threading.Tasks.ValueTask");

            if (returnsTask && !methodSymbol.Name.EndsWith("Async"))
            {
                var diagnostic = Diagnostic.Create(Rule, methodSymbol.Locations[0], methodSymbol.Name);
                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
