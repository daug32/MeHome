using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeHome.TelegramBot.Messages.Extensions;

public static class UpdateExtensions
{
    public static long? GetChatId( this Update updateDto )
    {
        if ( updateDto.Type == UpdateType.Message )
        {
            return updateDto.Message!.Chat.Id;
        }

        if ( updateDto.Type == UpdateType.CallbackQuery )
        {
            return updateDto.CallbackQuery!.From.Id;
        }

        return null;
    }
}
