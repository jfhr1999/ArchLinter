using System.Threading.Tasks;
using ArchLinter.Analyzers;
using Xunit;
using VerifyCS = ArchLinter.Tests.Verifiers.CSharpAnalyzerVerifier<ArchLinter.Analyzers.DirectDbInControllerAnalyzer>;

namespace ArchLinter.Tests
{
    public class DirectDbInControllerAnalyzerTests
    {
        [Fact]
        public async Task DirectDbContextInstantiationInController_TriggersDiagnostic()
        {
            var testCode = @"
namespace System
{
    public interface IDisposable { void Dispose(); }
}

namespace TestNamespace
{
    public class AppDbContext : System.IDisposable
    {
        public void Dispose() { }
    }

    public class UserController
    {
        public void Index()
        {
            var db = {|#0:new AppDbContext()|};
        }
    }
}";

            var expected = VerifyCS.Diagnostic(DirectDbInControllerAnalyzer.DiagnosticId)
                .WithLocation(0)
                .WithArguments("UserController", "AppDbContext");

            await VerifyCS.VerifyAnalyzerAsync(testCode, expected);
        }

        [Fact]
        public async Task DirectDbContextInstantiationInService_TriggersNoDiagnostic()
        {
            var testCode = @"
namespace System
{
    public interface IDisposable { void Dispose(); }
}

namespace TestNamespace
{
    public class AppDbContext : System.IDisposable
    {
        public void Dispose() { }
    }

    public class UserService
    {
        public void Process()
        {
            var db = new AppDbContext();
        }
    }
}";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }
    }
}
