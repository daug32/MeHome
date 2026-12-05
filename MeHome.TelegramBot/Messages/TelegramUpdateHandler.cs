using MeHome.TelegramBot.Messages.Authentication;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Extensions;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MeHome.TelegramBot.Messages;

/// <summary>
/// Temporary handler that only logs incoming updates. Command routing is added
/// together with the purchases module use cases.
/// </summary>
public class TelegramUpdateHandler : ITelegramUpdateHandler
{
    private readonly ILogger<TelegramUpdateHandler> _logger;
    private readonly ITelegramAuthenticationService _telegramAuthenticationService;
    private readonly ITelegramContextFactory _telegramContextFactory;
    private readonly IBotStateHandlerFactory _botStateHandlerFactory;

    public TelegramUpdateHandler(
        ILogger<TelegramUpdateHandler> logger,
        ITelegramAuthenticationService telegramAuthenticationService,
        ITelegramContextFactory telegramContextFactory, IBotStateHandlerFactory botStateHandlerFactory )
    {
        _logger = logger;
        _telegramAuthenticationService = telegramAuthenticationService;
        _telegramContextFactory = telegramContextFactory;
        _botStateHandlerFactory = botStateHandlerFactory;
    }

    public async Task HandleAsync( Update update, CancellationToken token )
    {
        if ( ( update.Message ?? update.CallbackQuery?.Message )?.Chat.Type != ChatType.Private )
        {
            return;
        }

        _logger.LogInformation(
            "Received Telegram update {UpdateId} of type {UpdateType} from chat {ChatId}",
            update.Id,
            update.Type,
            update.GetChatId() );

        TelegramContext ctx = await _telegramContextFactory.CreateAsync( update, token );

        // Пользователь не зарегистрирован или просит повторную аутентификацию
        if ( ctx.NeedAuthentication )
        {
            await _telegramAuthenticationService.AuthenticateAsync( update, token );
            return;
        }

        await _botStateHandlerFactory.Create( ctx ).HandleAsync( ctx, token );
    }
}
