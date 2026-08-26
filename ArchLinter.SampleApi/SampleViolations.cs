using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ArchLinter.SampleApi;

// Dummy DbContext for ARCH003 demonstration
public class AppDbContext : System.IDisposable
{
    public void Dispose() { }
}

// Violates ARCH002: Interface does not start with 'I'
public interface UserStore
{
    void Save();
}

public class UserService
{
    // Violates ARCH001: Returns Task but missing 'Async' suffix
    public Task FetchUserData()
    {
        return Task.CompletedTask;
    }
}

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        // Violates ARCH003: Controller instantiates DbContext directly
        using var db = new AppDbContext();
        return Ok();
    }
}
