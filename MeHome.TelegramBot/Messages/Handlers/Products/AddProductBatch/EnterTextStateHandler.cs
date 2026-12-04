using System.Globalization;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;

public class EnterTextStateHandler : IBotStateHandler
{
    private readonly IStepHandler _stepHandler;

    public TelegramUserState State { get; } = TelegramUserState.ProductBatch_WaitingAdditionCount;

    public EnterTextStateHandler( IStepHandler stepHandler )
    {
        _stepHandler = stepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        string strBatchCount = ctx.Message;
        if ( String.IsNullOrWhiteSpace( strBatchCount ) ||
            !Decimal.TryParse( strBatchCount.Replace( ',', '.' ), NumberStyles.Number & ~NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out decimal batchCount ) )
        {
            await ctx.SendMessage( 
                "Введено не число", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        if ( batchCount < 0 )
        {
            await ctx.SendMessage( 
                "Введено некорректное число",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( batchCount, ctx, token );
    }
}
