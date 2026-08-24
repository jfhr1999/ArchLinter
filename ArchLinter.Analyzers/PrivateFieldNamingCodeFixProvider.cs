using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes; // <-- REQUIRED for CodeFixProvider base class
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;

namespace ArchLinter.Analyzers
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(PrivateFieldNamingCodeFixProvider)), Shared]
    public class PrivateFieldNamingCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds
        => ImmutableArray.Create(PrivateFieldNamingAnalyzer.DiagnosticId);

        public sealed override FixAllProvider GetFixAllProvider()
        => WellKnownFixAllProviders.BatchFixer;

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
            var diagnostic = context.Diagnostics.First();
            var diagnosticSpan = diagnostic.Location.SourceSpan;

            // Find the variable declarator syntax node identified by the diagnostic
            var declarator = root?.FindToken(diagnosticSpan.Start).Parent?.AncestorsAndSelf()
                .OfType<VariableDeclaratorSyntax>().FirstOrDefault();

            if (declarator == null) return;

            // Register code action to rename token with an underscore
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: $"Prefix field with '_'",
                    createChangedSolution: c => AddUnderscoreToFieldAsync(context.Document, declarator, c),
                    equivalenceKey: nameof(PrivateFieldNamingCodeFixProvider)),
                diagnostic);
        }

        private static async Task<Solution> AddUnderscoreToFieldAsync(
            Document document,
            VariableDeclaratorSyntax declarator,
            CancellationToken cancellationToken)
        {
            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            var fieldSymbol = semanticModel.GetDeclaredSymbol(declarator, cancellationToken);

            if (fieldSymbol == null) return document.Project.Solution;

            string newName = "_" + fieldSymbol.Name;

            // Use Roslyn Renamer to safely update all references across the codebase
            var solution = document.Project.Solution;
            var options = solution.Workspace.Options;
            var newSolution = await Renamer.RenameSymbolAsync(
                solution,
                fieldSymbol,
                newName,
                options,
                cancellationToken).ConfigureAwait(false);

            return newSolution;
        }
    }
}
