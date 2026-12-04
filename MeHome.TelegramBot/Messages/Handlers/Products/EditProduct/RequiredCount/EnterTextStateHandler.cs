using MeHome.TelegramBot.Messages.Common;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.RequiredCount;

public class EnterTextStateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;

    public TelegramUserState State { get; } = TelegramUserState.UpdateProduct_WaitingProductRequiredCount;

    public EnterTextStateHandler( IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {

        if ( !ProductQuantityParser.TryParse( ctx.Message, out decimal newRequiredCount ) )
        {
            await ctx.SendMessage( 
                ctx.Resources.Validation_NotNumber( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( newRequiredCount < 0 )
        {
            await ctx.SendMessage( 
                ctx.Resources.Edit_InvalidRequiredCount( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( newRequiredCount, ctx, token );
    }
}