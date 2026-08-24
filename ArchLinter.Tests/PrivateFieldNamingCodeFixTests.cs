using ArchLinter.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Testing.Verifiers;
using System.Threading.Tasks;
using Xunit;

namespace ArchLinter.Tests
{
    public class PrivateFieldNamingCodeFixTests
    {
        [Fact]
        public async Task MissingUnderscore_AppliesCodeFixCorrectly()
        {
            var testCode = @"
public class OrderProcessor
{
    private int {|#0:maxRetries|};

    public int GetRetries()
    {
        return maxRetries;
    }
}";

            var fixedCode = @"
public class OrderProcessor
{
    private int _maxRetries;

    public int GetRetries()
    {
        return _maxRetries;
    }
}";

            var test = new CSharpCodeFixTest<PrivateFieldNamingAnalyzer, PrivateFieldNamingCodeFixProvider, XUnitVerifier>
            {
                TestCode = testCode,
                FixedCode = fixedCode
            };

            test.ExpectedDiagnostics.Add(
                new DiagnosticResult(PrivateFieldNamingAnalyzer.DiagnosticId, DiagnosticSeverity.Warning)
                    .WithLocation(0)
                    .WithArguments("maxRetries"));

            await test.RunAsync();
        }
    }
}
