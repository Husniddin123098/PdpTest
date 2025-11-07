using Microsoft.EntityFrameworkCore;
using PdpUniversityApi.Data;
using PdpUniversityApi.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace PdpUniversityApi.Services
{
    public class TelegramUpdateHandler
    {
        private readonly AppDbContext _db;

        public TelegramUpdateHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
        {
            if (update.Type != UpdateType.Message || update.Message == null) return;

            var message = update.Message;
            var chatId = message.Chat.Id;

            if (!string.IsNullOrEmpty(message.Text) && message.Text.Trim() == "/start")
            {
                var button = new KeyboardButton("📱 Share contact") { RequestContact = true };
                var keyboard = new ReplyKeyboardMarkup(new[] { new[] { button } })
                {
                    ResizeKeyboard = true,
                    OneTimeKeyboard = true
                };

                await bot.SendTextMessageAsync(
                    chatId: chatId,
                    text: "Salom! Kod olish uchun telefon raqamingizni yuboring 👇",
                    replyMarkup: keyboard,
                    cancellationToken: ct
                );
                return;
            }

            if (message.Contact != null)
            {
                var phone = message.Contact.PhoneNumber ?? "";
                var username = message.From?.Username ?? $"user{chatId}";
                var code = new Random().Next(100000, 999999).ToString();

                var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.TelegramId == chatId, ct);

                if (existingUser == null)
                {
                    var newUser = new UserRecord
                    {
                        TelegramId = chatId,
                        Username = username,
                        PhoneNumber = phone,
                        Code = code,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _db.Users.AddAsync(newUser, ct);
                }
                else
                {
                    existingUser.PhoneNumber = phone;
                    existingUser.Code = code;
                    existingUser.Username = username;
                    _db.Users.Update(existingUser);
                }

                await _db.SaveChangesAsync(ct);

                await bot.SendTextMessageAsync(
                    chatId: chatId,
                    text: $"✅ Sizning bir martalik parolingiz: <b>{code}</b>\nUsername: @{username}",
                    parseMode: ParseMode.Html,
                    cancellationToken: ct
                );
            }
        }

        public Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, CancellationToken ct)
        {
            Console.WriteLine($"❌ Telegram xato: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}