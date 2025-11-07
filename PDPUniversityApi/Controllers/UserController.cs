using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PdpUniversityApi.Data;

namespace PdpUniversityApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 Barcha foydalanuvchilarni ko‘rish
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }

    // 🔹 Telegram ID orqali foydalanuvchini topish
    [HttpGet("{telegramId:long}")]
    public async Task<IActionResult> GetByTelegramId(long telegramId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.TelegramId == telegramId);
        if (user == null)
            return NotFound("Foydalanuvchi topilmadi");
        return Ok(user);
    }
}