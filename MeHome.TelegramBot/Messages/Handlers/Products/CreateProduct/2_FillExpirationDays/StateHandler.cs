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
                "Нужно указать число дней, за которые портится продукт", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( !Int32.TryParse( strProductExpirationDays, out Int32 productExpirationDays ) )
        {
            await ctx.SendMessage(
                "Введено не число", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( productExpirationDays < 0 || productExpirationDays > 365 )
        {
            await ctx.SendMessage( 
                "Введено некорректное число дней",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( productExpirationDays, ctx, token );
    }
}