using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products;

public class ListProductsButtonHandler : ITelegramButtonHandler
{
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IOperationCancellationService _operationCancellationService;

    public ListProductsButtonHandler( 
        ISendProductsListService sendProductsListService,
        IOperationCancellationService operationCancellationService )
    {
        _sendProductsListService = sendProductsListService;
        _operationCancellationService = operationCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        await _operationCancellationService.CancelAsync( ctx, token );
        await _sendProductsListService.SendProductsListAsync( ctx, ctx.Resources.Products_Title( ctx.Locale ), token );
    }
}
