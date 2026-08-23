using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VerifyCS = ArchLinter.Tests.Verifiers.CSharpAnalyzerVerifier<ArchLinter.Analyzers.PrivateFiledNamingAnalyzer>;

namespace ArchLinter.Tests
{
    public class PrivateFieldNamingAnalyzerTests
    {
        [Fact]
        public async Task CorrectFieldNaming_ProducesNoDiagnostics()
        {
            var testCode = @"
public class OrderProcessor
{
    private readonly int _maxRetries;
}";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }

        [Fact]
        public async Task MissingUnderscore_TriggersWarning()
        {
            var testCode = @"
public class OrderProcessor
{
    private int {|#0:maxRetries|};
}";

            var expected = VerifyCS.Diagnostic("ARCH002")
                .WithLocation(0)
                .WithArguments("maxRetries");

            await VerifyCS.VerifyAnalyzerAsync(testCode, expected);
        }
    }
}
