using Microsoft.EntityFrameworkCore;
using PdpUniversityApi.Data;
using PdpUniversityApi.Services;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();

// ✅ Database (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Telegram Bot
builder.Services.AddSingleton<ITelegramBotClient>(sp =>
    new TelegramBotClient(builder.Configuration["TelegramBot:Token"]));

// ✅ TelegramUpdateHandler scoped, TelegramBotService hosted
builder.Services.AddScoped<TelegramUpdateHandler>();
builder.Services.AddHostedService<TelegramBotService>();

var app = builder.Build();

// wwwroot va static fayllar
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();
app.MapControllers();

// Root URL -> index.html
app.MapGet("/", context =>
{
    context.Response.Redirect("/index.html");
    return Task.CompletedTask;
});

app.Run();