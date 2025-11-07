using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdpUniversityApi.Data;

namespace PdpUniversityApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly AppDbContext _db;
    public LoginController(AppDbContext db) => _db = db;

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty; // without @
        public string Code { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Code))
            return BadRequest(new { message = "Username va Code kerak." });

        var usernameNormalized = req.Username.Trim().ToLower();

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username!.ToLower() == usernameNormalized && u.Code == req.Code);

        if (user == null)
            return Unauthorized(new { message = "Username yoki parol noto‘g‘ri." });

        // Agar xohlasangiz token yoki cookie qo'yishingiz mumkin; hozir oddiy yo'naltirish yetarli.
        return Ok(new { message = "OK" });
    }
}