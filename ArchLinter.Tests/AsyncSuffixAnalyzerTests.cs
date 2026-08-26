
using ArchLinter.Analyzers;
using VerifyCS = ArchLinter.Tests.Verifiers.CSharpCodeFixVerifier<
    ArchLinter.Analyzers.AsyncSuffixAnalizer,
    ArchLinter.Analyzers.AsyncSuffixCodeFixProvider>;

namespace ArchLinter.Tests
{
    public class AsyncSuffixAnalyzerTests
    {
        [Fact]
        public async Task CorrectAsyncNaming_ProducesNoDiagnostics()
        {
            var testCode = @"
using System.Threading.Tasks;

public class TestService
{
    public async Task FetchDataAsync()
    {
        await Task.Delay(1);
    }
}";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }

        [Fact]
        public async Task MissingAsyncSuffix_TriggersWarningAndAppliesFix()
        {
            var testCode = @"
using System.Threading.Tasks;

public class TestService
{
    public async Task {|#0:FetchData|}()
    {
        await Task.Delay(1);
    }
}";

            var fixedCode = @"
using System.Threading.Tasks;

public class TestService
{
    public async Task FetchDataAsync()
    {
        await Task.Delay(1);
    }
}";

            var expected = VerifyCS.Diagnostic("ARCH001")
                .WithLocation(0)
                .WithArguments("FetchData");

            await VerifyCS.VerifyCodeFixAsync(testCode, expected, fixedCode);
        }

        [Fact]
        public async Task TaskReturningMethodWithAsyncSuffix_TriggersNoDiagnostic()
        {
            var testCode = @"
using System.Threading.Tasks;

namespace TestNamespace;

public class TestService
{
    public Task FetchDataAsync()
    {
        return Task.CompletedTask;
    }
}";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }
    }
}
