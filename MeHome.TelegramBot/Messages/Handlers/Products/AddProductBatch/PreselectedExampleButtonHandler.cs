using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;

public class PreselectedExampleButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long DraftId { get; set; }
        public decimal AddCount { get; set; }
    }

    private readonly IEditProductBatchCancellationService _editProductBatchCancellationService;
    private readonly IStepHandler _stepHandler;

    public PreselectedExampleButtonHandler( IEditProductBatchCancellationService editProductBatchCancellationService, IStepHandler stepHandler )
    {
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        if ( ctx.UserModel.TelegramUser.State != TelegramUserState.ProductBatch_WaitingAdditionCount )
        {
            return;
        }
        await _stepHandler.ProcessStepAsync( data.AddCount, ctx, token, data.DraftId );
    }
}
