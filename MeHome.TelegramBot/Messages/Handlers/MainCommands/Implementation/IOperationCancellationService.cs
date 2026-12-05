using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

public interface IOperationCancellationService
{
    Task CancelAsync( TelegramContext ctx, CancellationToken token );
}
