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
                "Нужно указать желаемое число продуктов, которое необходимо иметь в запасе",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( !Decimal.TryParse( strProductsRequiredCount, out decimal productsRequiredCount ) )
        {
            await ctx.SendMessage( 
                "Введено не число",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( productsRequiredCount < 0 )
        {
            await ctx.SendMessage( 
                "Введено некорректное желаемое число продуктов", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( productsRequiredCount, ctx, token );
    }
}