using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public class ButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public int ExpirationDays { get; set; }
    }

    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IStepHandler _stepHandler;

    public ButtonHandler( 
        ICreateProductStateCancellationService createProductStateCancellationService, 
        IStepHandler stepHandler )
    {
        _createProductStateCancellationService = createProductStateCancellationService;
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( ctx.UserModel.TelegramUser.State != TelegramUserState.CreateProduct_WaitingProductExpirationDays )
        {
            return;
        }
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }
        
        await _stepHandler.ProcessStepAsync( data.ExpirationDays, ctx, token );
    }
}