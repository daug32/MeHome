using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.TelegramBot.Messages.Handlers.StateHandlers;

public class BotStateHandlerFactory : IBotStateHandlerFactory
{
    private readonly FreeBotStateHandler _freeBotStateHandler;
    private readonly Dictionary<TelegramUserState, IBotStateHandler> _stateHandlers;

    public BotStateHandlerFactory( IServiceProvider serviceProvider, FreeBotStateHandler freeBotStateHandler )
    {
        _freeBotStateHandler = freeBotStateHandler;
        _stateHandlers = serviceProvider
            .GetServices<IBotStateHandler>()
            .ToDictionary( x => x.State, x => x );
    }

    public IBotStateHandler Create( TelegramContext ctx )
    {
        return ctx.ActionType == TelegramActionType.ButtonCallback
            ? _freeBotStateHandler
            : _stateHandlers[ ctx.UserModel.TelegramUser.State ];
    }
}
