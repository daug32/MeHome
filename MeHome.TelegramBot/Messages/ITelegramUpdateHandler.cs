using Telegram.Bot.Types;

namespace MeHome.TelegramBot.Messages;

public interface ITelegramUpdateHandler
{
    Task HandleAsync( Update update, CancellationToken token );
}
