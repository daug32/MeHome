using MeHome.Resources;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class MenuCommandHandler : ITelegramCommandHandler
{
    public string CommandName { get; } = "/menu";

    private readonly ISendMenuService _sendMenuService;

    private readonly ITelegramBotResource _resources;

    public MenuCommandHandler( ITelegramBotResource resources, ISendMenuService sendMenuService )
    {
        _resources = resources;
        _sendMenuService = sendMenuService;
    }

    public string GetCommandDescription( string locale )
    {
        return _resources.Menu_Description( locale );
    }

    public Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        return _sendMenuService.SendMenuAsync( ctx, token );
    }
}
