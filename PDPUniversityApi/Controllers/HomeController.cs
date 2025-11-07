using Microsoft.AspNetCore.Mvc;

namespace PdpUniversityApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult GetWelcome()
    {
        return Ok("🎓 Xush kelibsiz PDP University saytiga!");
    }
}