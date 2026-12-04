using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public class StateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;

    public TelegramUserState State { get; } = TelegramUserState.CreateProduct_WaitingProductExpirationDays;

    public StateHandler(
        IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        string strProductExpirationDays = ctx.Message.Trim();
        if ( String.IsNullOrWhiteSpace( strProductExpirationDays ) )
        {
            await ctx.SendMessage( 
                ctx.Resources.Create_ExpirationDaysExpected( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( !Int32.TryParse( strProductExpirationDays, out Int32 productExpirationDays ) )
        {
            await ctx.SendMessage(
                ctx.Resources.Validation_NotNumber( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( productExpirationDays < 0 || productExpirationDays > 365 )
        {
            await ctx.SendMessage( 
                ctx.Resources.Create_InvalidExpirationDays( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( productExpirationDays, ctx, token );
    }
}