using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._4_FillActualCount;

public class StateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;

    public TelegramUserState State { get; } = TelegramUserState.CreateProduct_WaitingProductActualCount;

    public StateHandler( IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        string strActualCount = ctx.Message.Trim();
        if ( string.IsNullOrWhiteSpace( strActualCount ) )
        {
            await ctx.SendMessage(
                "Нужно указать уже существующее число продуктов",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( !Decimal.TryParse( strActualCount, out decimal productsActualCount ) )
        {
            await ctx.SendMessage(
                "Введено не число", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( productsActualCount < 0 )
        {
            await ctx.SendMessage(
                "Введено некорректное число продуктов", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( productsActualCount, ctx, token );
    }
}