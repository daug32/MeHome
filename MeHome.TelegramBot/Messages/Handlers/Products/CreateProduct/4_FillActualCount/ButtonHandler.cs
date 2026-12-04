using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._4_FillActualCount;

public class ButtonHandler : ITelegramButtonHandler
{
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IStepHandler _stepHandler;

    public class InlineData
    {
        public decimal ActualCount { get; set; }
    }

    public ButtonHandler( 
        ICreateProductStateCancellationService createProductStateCancellationService,
        IStepHandler stepHandler )
    {
        _createProductStateCancellationService = createProductStateCancellationService;
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        await _stepHandler.ProcessStepAsync( data.ActualCount, ctx, token );
    }
}