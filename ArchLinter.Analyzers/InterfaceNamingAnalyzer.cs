using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace ArchLinter.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class InterfaceNamingAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "ARCH002";

        private static readonly DiagnosticDescriptor Rule = new(
            DiagnosticId,
            "Interface names must start with 'I'",
            "Interface '{0}' should start with an uppercase 'I' (e.g., 'I{0}')",
            "Naming",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: "Enforces the standard C# naming convention where interface names begin with an uppercase 'I'.");

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxNodeAction(AnalyzeInterface, SyntaxKind.InterfaceDeclaration);
        }

        private static void AnalyzeInterface(SyntaxNodeAnalysisContext context)
        {
            var interfaceDeclaration = (InterfaceDeclarationSyntax)context.Node;
            string name = interfaceDeclaration.Identifier.Text;

            // Check if interface name does NOT start with 'I' followed by an uppercase letter
            if (string.IsNullOrEmpty(name) || !name.StartsWith("I") || (name.Length > 1 && !char.IsUpper(name[1])))
            {
                var diagnostic = Diagnostic.Create(
                    Rule,
                    interfaceDeclaration.Identifier.GetLocation(),
                    name);

                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
