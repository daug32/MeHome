using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

public class SetProductBatchCountByDateSelectDateButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long BatchId { get; set; }
    }

    private readonly ISetProductBatchCountByDateStepHandler _setProductBatchCountByDateStepHandler;
    private readonly IEditProductBatchCancellationService _editProductBatchCancellationService;

    public SetProductBatchCountByDateSelectDateButtonHandler( 
        IEditProductBatchCancellationService editProductBatchCancellationService, 
        ISetProductBatchCountByDateStepHandler setProductBatchCountByDateStepHandler )
    {
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _setProductBatchCountByDateStepHandler = setProductBatchCountByDateStepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        await _setProductBatchCountByDateStepHandler.ProcessStepAsync( data.BatchId, ctx, token );
    }
}
