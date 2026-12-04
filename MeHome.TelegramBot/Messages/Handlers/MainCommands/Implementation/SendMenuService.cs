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
            "Меню бота",
            x => x
                .AddButton<ListProductsButtonHandler>( "Просмотреть продукты" )
                .AddNewRow()
                .AddButton<GetMissingProductsButtonHandler>( "Показать список нехватающих продуктов" ),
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

        List<long> productIds = products.Select( x => x.Id ).ToList();
        List<ProductBatch> batches = await _productBatchRepository.FindAsync(
            x => productIds.Contains( x.ProductId ) && x.Count > 0,
            token );

        List<string> missingProducts = new List<string>();
        foreach ( Product product in products.OrderBy( x => x.Name ) )
        {
            decimal requiredCount = product.RequiredCount;
            decimal actualCount = batches.Sum( x => x.ProductId == product.Id ? x.Count : 0 );

            if ( actualCount / requiredCount >= 0.5M )
            {
                continue;
            }

            var productMessage = $"{product.GetPrettyName()} — " +
                $"нужно {PrettyPrinter.Print( product.RequiredCount - actualCount )} — " +
                $"{PrettyPrinter.Print( actualCount )} из {PrettyPrinter.Print( product.RequiredCount )}";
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
                ? $"Список нехватающих продуктов:\n{message.Trim()}"
                : "Все на месте",
            x => x.AddButton<MenuButtonHandler>( "« Назад в меню" ),
            token );
    }
}