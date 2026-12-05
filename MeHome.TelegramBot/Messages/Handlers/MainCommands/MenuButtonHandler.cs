using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class MenuButtonHandler : ITelegramButtonHandler
{
    private readonly ISendMenuService _sendMenuService;

    public MenuButtonHandler( ISendMenuService sendMenuService )
    {
        _sendMenuService = sendMenuService;
    }

    public Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        return _sendMenuService.SendMenuAsync( ctx, token );
    }
}
