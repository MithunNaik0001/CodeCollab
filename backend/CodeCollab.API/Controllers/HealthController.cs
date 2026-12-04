using Microsoft.AspNetCore.Mvc;

namespace CodeCollab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MithunController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            application = "CodeCollab API",
            timestamp = DateTime.UtcNow
        });
    }
}