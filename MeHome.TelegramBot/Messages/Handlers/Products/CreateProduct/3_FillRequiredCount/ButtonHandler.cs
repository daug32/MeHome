using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._3_FillRequiredCount;

public class ButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long DraftId { get; set; }
        public decimal RequiredCount { get; set; }
    }

    private readonly IStepHandler _stepHandler;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;

    public ButtonHandler(
        IStepHandler stepHandler, 
        ICreateProductStateCancellationService createProductStateCancellationService )
    {
        _stepHandler = stepHandler;
        _createProductStateCancellationService = createProductStateCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        if ( ctx.UserModel.TelegramUser.State != TelegramUserState.CreateProduct_WaitingProductRequiredCount )
        {
            return;
        }
        await _stepHandler.ProcessStepAsync( data.RequiredCount, ctx, token, data.DraftId );
    }
}
