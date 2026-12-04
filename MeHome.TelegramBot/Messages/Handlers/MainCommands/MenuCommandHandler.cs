using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class MenuCommandHandler : ITelegramCommandHandler
{
    public string CommandName { get; } = "/menu";

    private readonly ISendMenuService _sendMenuService;

    public MenuCommandHandler( ISendMenuService sendMenuService )
    {
        _sendMenuService = sendMenuService;
    }

    public string GetCommandDescription()
    {
        return "Получить меню команд";
    }

    public Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        return _sendMenuService.SendMenuAsync( ctx, token );
    }
}