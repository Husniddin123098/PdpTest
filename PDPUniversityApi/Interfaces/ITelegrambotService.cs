
using System.Threading;
using System.Threading.Tasks;

namespace PdpUniversityApi.Interfaces;

public interface ITelegramBotService
{
    Task StartAsync(CancellationToken cancellationToken);
}