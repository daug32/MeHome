using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Common;

public interface ITelegramCommandHandler
{
    public string CommandName { get; }

    string GetCommandDescription();

    Task HandleAsync( TelegramContext ctx, CancellationToken token );
}