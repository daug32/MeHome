using MeHome.Application.Telegram;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using Telegram.Bot;

namespace MeHome.TelegramBot.Messages.Handlers.StateHandlers;

public class FreeBotStateHandler : IBotStateHandler
{
    private readonly ITelegramBotClient _telegramBotClient;
    private readonly ITelegramCallbackRepository _telegramCallbackRepository;

    public TelegramUserState State { get; } = TelegramUserState.Free;

    public FreeBotStateHandler(
        ITelegramBotClient telegramBotClient, 
        ITelegramCallbackRepository telegramCallbackRepository )
    {
        _telegramBotClient = telegramBotClient;
        _telegramCallbackRepository = telegramCallbackRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        if ( ctx.ActionType == TelegramActionType.TextMessage )
        {
            ITelegramCommandHandler? commandHandler = ctx.GetTelegramCommand( ctx.Message );
            if ( commandHandler is not null )
            {
                await commandHandler.HandleAsync( ctx, token );
                return;
            }

            await ctx.UnknownCommandHandler.HandleAsync( ctx, token );
            return;
        }

        if ( ctx.ActionType == TelegramActionType.ButtonCallback )
        {
            TelegramCallback? callback = await ParseCallbackAsync( ctx.UpdateDto.CallbackQuery?.Data, token );
            
            ITelegramButtonHandler? handler = ctx.GetButtonHandler( callback?.HandlerTypeName );
            if ( handler is not null )
            {
                await handler.HandleAsync( ctx, callback!, token );
            }
            else
            {
                await ctx.UnknownCommandHandler.HandleAsync( ctx, token );
            }
            
            await _telegramBotClient.AnswerCallbackQuery(
                callbackQueryId: ctx.UpdateDto.CallbackQuery?.Id,
                cancellationToken: token );
            
            return;
        }

        // Событие не поддерживается
    }

    private async Task<TelegramCallback?> ParseCallbackAsync( string? callbackId, CancellationToken token )
    {
        return TelegramCallback.IsCallback( callbackId ) 
            ? await _telegramCallbackRepository.FirstOrDefaultAsync( x => x.Id == callbackId, token )
            : null;
    }
}