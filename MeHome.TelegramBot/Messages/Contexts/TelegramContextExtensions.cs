using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace MeHome.TelegramBot.Messages.Contexts;

/// <summary>Отправка сообщений в текущий чат Telegram.</summary>
public static class TelegramContextExtensions
{
    public static Task SendMessage( this TelegramContext ctx, string text, CancellationToken token )
    {
        return ctx.BotClient.SendMessage( ctx.ChatId, text, cancellationToken: token );
    }

    /// <summary>Показывает сообщение с кнопками. При нажатии кнопки обновляет исходное сообщение, если не запрошено новое.</summary>
    public static async Task SendMessage(
        this TelegramContext ctx,
        string text,
        Func<IKeyboardBuilderFactory.IBuilder, IKeyboardBuilderFactory.IBuilder> configureButtons,
        CancellationToken token,
        bool sendNewMessage = false )
    {
        InlineKeyboardMarkup keyboard = await configureButtons( ctx.KeyboardBuilderFactory.CreateBuilder() ).BuildAsync( token );

        if ( !sendNewMessage && ctx.ActionType == TelegramActionType.ButtonCallback )
        {
            try
            {
                await ctx.BotClient.EditMessageText(
                    ctx.ChatId,
                    ctx.UpdateDto.CallbackQuery.Message.Id,
                    text,
                    replyMarkup: keyboard,
                    cancellationToken: token );

                return;
            }
            catch
            {
                // ignored
            }
        }

        await ctx.BotClient.SendMessage(
            ctx.ChatId,
            text,
            replyMarkup: keyboard,
            cancellationToken: token );
    }

    public static async Task SendMessageWithCancelButtonAsync(
        this TelegramContext ctx,
        string message,
        CancellationToken token )
    {
        await ctx.SendMessage(
            message,
            keyboard => keyboard.AddButton<CancelOperationButtonHandler>( ctx.Resources.Common_Cancel( ctx.Locale ) ),
            token );
    }
}
