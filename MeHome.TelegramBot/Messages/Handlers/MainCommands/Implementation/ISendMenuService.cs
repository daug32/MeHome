using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

public interface ISendMenuService
{
    Task SendMenuAsync( TelegramContext ctx, CancellationToken token );
}
