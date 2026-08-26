using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace ArchLinter.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class DirectDbInControllerAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "ARCH003";

        private static readonly DiagnosticDescriptor Rule = new(
            DiagnosticId,
            "Controllers should not instantiate DbContext or Database directly",
            "Controller '{0}' directly instantiates database context '{1}'. Use dependency injection instead.",
            "Architecture",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: "Enforces separation of concerns by preventing API controllers from instantiating database contexts directly.");

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression);
        }

        private static void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
        {
            var objectCreation = (ObjectCreationExpressionSyntax)context.Node;

            // Ensure the object creation is inside a Class
            var classDeclaration = objectCreation.Ancestors().OfType<ClassDeclarationSyntax>().FirstOrDefault();
            if (classDeclaration == null) return;

            // Check if the enclosing class is a Controller (by naming convention)
            string className = classDeclaration.Identifier.Text;
            if (!className.EndsWith("Controller")) return;

            // Check if created object is a DbContext/Database type
            var typeInfo = context.SemanticModel.GetTypeInfo(objectCreation);
            var createdType = typeInfo.Type;
            if (createdType == null) return;

            string createdTypeName = createdType.Name;
            bool isDbContext = createdTypeName.EndsWith("DbContext") ||
                               createdType.AllInterfaces.Any(i => i.Name == "IDisposable" && createdTypeName.Contains("Context"));

            if (isDbContext)
            {
                var diagnostic = Diagnostic.Create(
                    Rule,
                    objectCreation.GetLocation(),
                    className,
                    createdTypeName);

                context.ReportDiagnostic(diagnostic);
            }
        }
    }
}
