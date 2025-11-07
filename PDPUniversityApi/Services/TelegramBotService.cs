using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace PdpUniversityApi.Services
{
    public class TelegramBotService : BackgroundService
    {
        private readonly ITelegramBotClient _botClient;
        private readonly IServiceScopeFactory _scopeFactory;

        public TelegramBotService(ITelegramBotClient botClient, IServiceScopeFactory scopeFactory)
        {
            _botClient = botClient;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var me = await _botClient.GetMeAsync(cancellationToken: stoppingToken);
            Console.WriteLine($"Bot @{me.Username} ishlayapti...");

            _botClient.StartReceiving(
                updateHandler: async (bot, update, ct) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var handler = scope.ServiceProvider.GetRequiredService<TelegramUpdateHandler>();
                    await handler.HandleUpdateAsync(bot, update, ct);
                },
                pollingErrorHandler: async (bot, exception, ct) =>
                {
                    using var scope = _scopeFactory.CreateScope();
                    var handler = scope.ServiceProvider.GetRequiredService<TelegramUpdateHandler>();
                    await handler.HandleErrorAsync(bot, exception, ct);
                },
                receiverOptions: new Telegram.Bot.Polling.ReceiverOptions
                {
                    AllowedUpdates = Array.Empty<UpdateType>()
                },
                cancellationToken: stoppingToken
            );

            await Task.Delay(-1, stoppingToken);
        }
    }
}