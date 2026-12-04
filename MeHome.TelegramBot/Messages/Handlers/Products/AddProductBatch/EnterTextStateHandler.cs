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
                ctx.Resources.Validation_NotNumber( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( batchCount < 0 )
        {
            await ctx.SendMessage( 
                ctx.Resources.Validation_InvalidCount( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        await _stepHandler.ProcessStepAsync( batchCount, ctx, token );
    }
}
