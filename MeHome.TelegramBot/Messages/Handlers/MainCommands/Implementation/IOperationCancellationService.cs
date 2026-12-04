using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

public interface IOperationCancellationService
{
    public Task CancelAsync( TelegramContext ctx, CancellationToken token );
}