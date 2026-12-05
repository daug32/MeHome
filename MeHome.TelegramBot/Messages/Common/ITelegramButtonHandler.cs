using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Common;

public interface ITelegramButtonHandler
{
    Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token );
}
