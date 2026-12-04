using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.RequiredCount;

public class PreselectedExampleButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public decimal RequiredCount { get; set; }
    }
    
    private readonly IEditProductCancellationService _editProductCancellationService;
    private readonly IStepHandler _stepHandler;
    
    public PreselectedExampleButtonHandler( 
        IEditProductCancellationService editProductCancellationService,
        IStepHandler stepHandler )
    {
        _editProductCancellationService = editProductCancellationService;
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token ); 
            return;
        }

        await _stepHandler.ProcessStepAsync( data.RequiredCount, ctx, token );
    }
}