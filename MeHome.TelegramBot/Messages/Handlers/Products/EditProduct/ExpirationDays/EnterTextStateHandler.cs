using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.ExpirationDays;

public class EnterTextStateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;
    public TelegramUserState State { get; } = TelegramUserState.UpdateProduct_WaitingProductExpirationDays;

    public EnterTextStateHandler( IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        if ( !Int32.TryParse( ctx.Message, out int newExpirationDays ) )
        {
            await ctx.SendMessage( 
                "Введено не число", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( newExpirationDays < 0 || newExpirationDays > 365 )
        {
            await ctx.SendMessage( 
                "Введно некорректное число дней",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( newExpirationDays, ctx, token );
    }
}