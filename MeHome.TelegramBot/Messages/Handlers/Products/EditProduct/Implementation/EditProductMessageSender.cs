using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProduct;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

public class EditProductMessageSender : IEditProductMessageSender
{
    private readonly IProductPrinter _productPrinter;
    private readonly IProductBatchRepository _productBatchRepository;

    public EditProductMessageSender( 
        IProductPrinter productPrinter,
        IProductBatchRepository productBatchRepository )
    {
        _productPrinter = productPrinter;
        _productBatchRepository = productBatchRepository;
    }

    public async Task SendMessageAsync( TelegramContext ctx, Product product, string? customMessage, CancellationToken token )
    {
        decimal actualProductCount  = await _productBatchRepository.CountAvailableProductsAsync( product.Id, token );

        string message = _productPrinter.CreateMessage( product, actualProductCount );
        if ( !String.IsNullOrWhiteSpace( customMessage ) )
        {
            message = $"{customMessage}\n{message}";
        }
        
        await ctx.SendMessage(
            message,
            keyboard => keyboard
                .AddButton<EditProductButtonHandler, EditProductButtonHandler.InlineData>(
                    "Изменить",
                    new EditProductButtonHandler.InlineData() { ProductId = product.Id } )
                .AddButton<RemoveProductButtonHandler, RemoveProductButtonHandler.InlineData>(
                    "Удалить",
                    new RemoveProductButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<AddProductBatchButtonHandler, AddProductBatchButtonHandler.InlineData>(
                    "Я купил",
                    new AddProductBatchButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<RemoveProductBatchButtonHandler, RemoveProductBatchButtonHandler.InlineData>(
                    "Я использовал",
                    new RemoveProductBatchButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<ListProductsButtonHandler>( "« Назад к продуктам" )
                .AddNewRow()
                .AddButton<ListProductsGroupButtonHandler, ListProductsGroupButtonHandler.InlineData>(
                    $"« Назад к {ProductGroupTypeDisplay.Translate( product.GroupType )}",
                    new ListProductsGroupButtonHandler.InlineData()
                    {
                        GroupType = product.GroupType,
                    } ),
            token );
    }
}