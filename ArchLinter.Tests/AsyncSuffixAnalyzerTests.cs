using Microsoft.CodeAnalysis.Testing;
using Xunit;
using ArchLinter.Analyzers;
using ArchLinter.Tests.Verifiers;
using VerifyCS = ArchLinter.Tests.Verifiers.CSharpAnalyzerVerifier<ArchLinter.Analyzers.AsyncSuffixAnalizer>;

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
        public async Task MissingAsyncSuffix_TriggersWarning()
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

            var expected = VerifyCS.Diagnostic("ARCH001")
                .WithLocation(0)
                .WithArguments("FetchData");

            await VerifyCS.VerifyAnalyzerAsync(testCode, expected);
        }
    }
}
