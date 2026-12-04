using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class CancelOperationButtonHandler : ITelegramButtonHandler
{
    private readonly IOperationCancellationService _operationCancellationService;

    public CancelOperationButtonHandler( IOperationCancellationService operationCancellationService )
    {
        _operationCancellationService = operationCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        await _operationCancellationService.CancelAsync( ctx, token );
        
        await ctx.SendMessage(
            ctx.Resources.Operation_Cancelled( ctx.Locale ),
            x => x.AddButton<MenuButtonHandler>( ctx.Resources.Menu_Back( ctx.Locale ) ),
            token );
    }
}