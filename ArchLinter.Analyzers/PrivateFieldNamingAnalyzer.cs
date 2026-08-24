using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;


namespace ArchLinter.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class PrivateFieldNamingAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "ARCH002";

        private static readonly DiagnosticDescriptor Rule = new(
            id: DiagnosticId,
            title: "Private field missing underscore prefix",
            messageFormat: "Private field '{0}' should start with an underscore '_'",
            category: "Architecture Rules",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSymbolAction(AnalyzeField, SymbolKind.Field);
        }

        private static void AnalyzeField(SymbolAnalysisContext context)
        {
            var fieldSymbol = (IFieldSymbol)context.Symbol;

            // Only inspect private, non-static, non-const fields
            if (fieldSymbol.DeclaredAccessibility == Accessibility.Private &&
                !fieldSymbol.IsStatic &&
                !fieldSymbol.IsConst &&
                !fieldSymbol.Name.StartsWith("_"))
            {
                var diagnostic = Diagnostic.Create(Rule, fieldSymbol.Locations[0], fieldSymbol.Name);
                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
