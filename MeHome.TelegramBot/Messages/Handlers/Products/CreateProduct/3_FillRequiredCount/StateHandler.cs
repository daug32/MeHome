using MeHome.TelegramBot.Messages.Common;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._3_FillRequiredCount;

public class StateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;

    public TelegramUserState State { get; } = TelegramUserState.CreateProduct_WaitingProductRequiredCount;

    public StateHandler( IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        string strProductsRequiredCount = ctx.Message.Trim();
        if ( string.IsNullOrWhiteSpace( strProductsRequiredCount ) )
        {
            await ctx.SendMessage(
                ctx.Resources.Create_RequiredCountExpected( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( !ProductQuantityParser.TryParse( strProductsRequiredCount, out decimal productsRequiredCount ) )
        {
            await ctx.SendMessage( 
                ctx.Resources.Validation_NotNumber( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( productsRequiredCount < 0 )
        {
            await ctx.SendMessage( 
                ctx.Resources.Create_InvalidRequiredCount( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( productsRequiredCount, ctx, token );
    }
}