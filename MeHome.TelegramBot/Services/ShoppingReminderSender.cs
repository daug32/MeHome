using MeHome.Application.Products;
using MeHome.Resources;
using MeHome.TelegramBot.Messages.Common;
using Microsoft.Extensions.Logging;
using Telegram.Bot;

namespace MeHome.TelegramBot.Services;

sealed internal class ShoppingReminderSender : IShoppingReminderSender
{
    private readonly ITelegramBotClient _client;
    private readonly ILogger<ShoppingReminderSender> _logger;
    private readonly ITelegramBotResource _resources;

    public ShoppingReminderSender(
        ITelegramBotClient client,
        ITelegramBotResource resources,
        ILogger<ShoppingReminderSender> logger )
    {
        _client = client;
        _resources = resources;
        _logger = logger;
    }

    public async Task SendAsync( long chatId, IReadOnlyList<ShoppingReminderItem> items, CancellationToken token )
    {
        const string locale = "ru";

        string text =
            $"{_resources.Reminder_Title( locale )}" +
            $"\n{String.Join( "\n", items.Select( item => $"{item.Name} — {_resources.Quantity( item.Quantity, item.Unit, locale )}" ) )}";

        try
        {
            while ( text.Length > 4096 )
            {
                int end = text.LastIndexOf( '\n', 4095 );
                if ( end <= 0 )
                {
                    end = Char.IsHighSurrogate( text[4095] ) ? 4095 : 4096;
                }

                await _client.SendMessage( chatId, text[..end], cancellationToken: token );
                text = text[end..].TrimStart( '\n' );
            }

            if ( text.Length > 0 )
            {
                await _client.SendMessage( chatId, text, cancellationToken: token );
            }
        }
        catch ( Exception error ) when ( !token.IsCancellationRequested )
        {
            _logger.LogError( error, "Shopping reminder delivery failed for chat {ChatId}", chatId );
        }
    }
}
