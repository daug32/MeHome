using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

public class RemoveProductBatchByDateSelectDateButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long BatchId { get; set; }
    }

    private readonly IRemoveProductByDateStepHandler _removeProductByDateStepHandler;
    private readonly IEditProductBatchCancellationService _editProductBatchCancellationService;

    public RemoveProductBatchByDateSelectDateButtonHandler(
        IEditProductBatchCancellationService editProductBatchCancellationService,
        IRemoveProductByDateStepHandler removeProductByDateStepHandler )
    {
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _removeProductByDateStepHandler = removeProductByDateStepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        await _removeProductByDateStepHandler.ProcessStepAsync( data.BatchId, ctx, token );
    }
}
