using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

public class SendMenuService : ISendMenuService
{
    public Task SendMenuAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage(
            ctx.Resources.Menu_Title( ctx.Locale ),
            x => x
                .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_View( ctx.Locale ) )
                .AddNewRow()
                .AddButton<GetMissingProductsButtonHandler>( ctx.Resources.Missing_Show( ctx.Locale ) )
                .AddNewRow()
                .AddButton<Notes.ListNotesButtonHandler>( ctx.Resources.Notes_Title( ctx.Locale ) )
                .AddNewRow()
                .AddButton<Settings.BotSettingsButtonHandler>( ctx.Resources.Settings_Title( ctx.Locale ) ),
            token );
    }
}

public class GetMissingProductsButtonHandler : ITelegramButtonHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IProductBatchRepository _productBatchRepository;

    public GetMissingProductsButtonHandler( 
        IProductRepository productRepository,
        IProductBatchRepository productBatchRepository )
    {
        _productRepository = productRepository;
        _productBatchRepository = productBatchRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        List<Product> products = await _productRepository.FindAsync(
            x => x.RequiredCount > 0,
            token );

        List<long> productIds = [ .. products.Select( x => x.Id ) ];
        List<ProductBatch> batches = await _productBatchRepository.FindAsync(
            x => productIds.Contains( x.ProductId ) && x.Count > 0,
            token );

        List<string> missingProducts = [];
        foreach ( Product product in products.OrderBy( x => x.Name ) )
        {
            decimal requiredCount = product.RequiredCount;
            decimal actualCount = batches.Sum( x => x.ProductId == product.Id ? x.Count : 0 );

            if ( actualCount / requiredCount >= 0.5M )
            {
                continue;
            }

            string productMessage = ctx.Resources.Missing_Product(
                product.GetPrettyName(),
                ctx.Resources.Quantity( product.RequiredCount - actualCount, product.Unit, ctx.Locale ),
                ctx.Resources.Quantity( actualCount, product.Unit, ctx.Locale ),
                ctx.Resources.Quantity( product.RequiredCount, product.Unit, ctx.Locale ),
                ctx.Locale );
            missingProducts.Add( productMessage );
        }

        string message = "";
        int index = 1;
        foreach ( string missingProduct in missingProducts )
        {
            message = $"{message}\n* {index}. {missingProduct}";
        }

        message = message.Trim();

        await ctx.SendMessage(
            missingProducts.Any()
                ? ctx.Resources.Missing_List( message.Trim(), ctx.Locale )
                : ctx.Resources.Missing_None( ctx.Locale ),
            x => x.AddButton<MenuButtonHandler>( ctx.Resources.Menu_BackToMenu( ctx.Locale ) ),
            token );
    }
}
