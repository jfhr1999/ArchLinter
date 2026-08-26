using ArchLinter.Analyzers;
using VerifyCS = ArchLinter.Tests.Verifiers.CSharpCodeFixVerifier<
    ArchLinter.Analyzers.InterfaceNamingAnalyzer,
    ArchLinter.Analyzers.InterfaceNamingCodeFixProvider>;

namespace ArchLinter.Tests
{
    public class InterfaceNamingAnalyzerTests
    {
        [Fact]
        public async Task InterfaceWithoutIPrefix_TriggersDiagnosticAndFixes()
        {
            var testCode = @"
namespace TestNamespace;

public interface UserStore
{
    void Save();
}";

            var fixedCode = @"
namespace TestNamespace;

public interface IUserStore
{
    void Save();
}";

            var expected = VerifyCS.Diagnostic(InterfaceNamingAnalyzer.DiagnosticId)
                .WithLocation(4, 18)
                .WithArguments("UserStore");

            await VerifyCS.VerifyCodeFixAsync(testCode, expected, fixedCode);
        }

        [Fact]
        public async Task InterfaceWithIPrefix_TriggersNoDiagnostic()
        {
            var testCode = @"
namespace TestNamespace;

public interface IUserStore
{
    void Save();
}";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }
    }
}
