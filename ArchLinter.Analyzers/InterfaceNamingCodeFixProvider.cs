using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;

namespace ArchLinter.Analyzers
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InterfaceNamingCodeFixProvider)), Shared]
    public class InterfaceNamingCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(InterfaceNamingAnalyzer.DiagnosticId);

        public sealed override FixAllProvider GetFixAllProvider() =>
            WellKnownFixAllProviders.BatchFixer;

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
            var diagnostic = context.Diagnostics.First();
            var diagnosticSpan = diagnostic.Location.SourceSpan;

            var declaration = root?.FindToken(diagnosticSpan.Start).Parent?.AncestorsAndSelf().OfType<InterfaceDeclarationSyntax>().First();
            if (declaration == null) return;

            context.RegisterCodeFix(
                CodeAction.Create(
                    title: $"Prefix with 'I'",
                    createChangedSolution: c => AddIPrefixAsync(context.Document, declaration, c),
                    equivalenceKey: nameof(InterfaceNamingCodeFixProvider)),
                diagnostic);
        }

        private static async Task<Solution> AddIPrefixAsync(Document document, InterfaceDeclarationSyntax declaration, CancellationToken cancellationToken)
        {
            var identifierToken = declaration.Identifier;
            var newName = "I" + identifierToken.Text;

            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            var declaredSymbol = semanticModel.GetDeclaredSymbol(declaration, cancellationToken);
            if (declaredSymbol == null) return document.Project.Solution;

            var solution = document.Project.Solution;
            return await Renamer.RenameSymbolAsync(solution, declaredSymbol, new SymbolRenameOptions(), newName, cancellationToken).ConfigureAwait(false);
        }
    }
}
