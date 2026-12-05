using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public interface IUnknownTelegramCommandHandler
{
    Task HandleAsync( TelegramContext ctx, CancellationToken token );
}
