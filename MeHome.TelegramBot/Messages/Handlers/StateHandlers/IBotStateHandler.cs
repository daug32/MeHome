using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.StateHandlers;

public interface IBotStateHandler
{
    public TelegramUserState State { get; }

    Task HandleAsync( TelegramContext ctx, CancellationToken token );
}