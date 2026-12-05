using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.StateHandlers;

public interface IBotStateHandlerFactory
{
    IBotStateHandler Create( TelegramContext ctx );
}
