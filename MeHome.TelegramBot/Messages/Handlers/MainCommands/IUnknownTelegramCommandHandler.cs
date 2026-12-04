using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public interface IUnknownTelegramCommandHandler
{
    public Task HandleAsync( TelegramContext ctx, CancellationToken token );
}