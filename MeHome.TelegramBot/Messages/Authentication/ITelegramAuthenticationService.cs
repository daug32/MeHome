using Telegram.Bot.Types;

namespace MeHome.TelegramBot.Messages.Authentication;

public interface ITelegramAuthenticationService
{
    Task<bool> AuthenticateAsync( Update updateDto, CancellationToken token );
}
