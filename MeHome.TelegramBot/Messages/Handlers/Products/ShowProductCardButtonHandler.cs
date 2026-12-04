using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProduct;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;
using MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

namespace MeHome.TelegramBot.Messages.Handlers.Products;

public class ShowProductCardButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IProductRepository _productRepository;
    private readonly IProductPrinter _productPrinter;
    private readonly IProductBatchRepository _productBatchRepository;

    public ShowProductCardButtonHandler( 
        IProductRepository productRepository,
        IProductPrinter productPrinter, 
        IProductBatchRepository productBatchRepository )
    {
        _productRepository = productRepository;
        _productPrinter = productPrinter;
        _productBatchRepository = productBatchRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? productInlineData ) )
        {
            return;
        }

        Product? product = await _productRepository.SingleOrDefaultAsync(
            x => x.Id == productInlineData.ProductId,
            token );
        if ( product is null )
        {
            await ctx.SendMessage(
                ctx.Resources.Product_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_View( ctx.Locale ) ),
                token );
            return;
        }

        decimal actualCount = await _productBatchRepository.CountAvailableProductsAsync( product.Id, token );
        
        await ctx.SendMessage(
            _productPrinter.CreateMessage( product, actualCount, ctx.Locale ),
            keyboard => keyboard
                .AddButton<EditProductButtonHandler, EditProductButtonHandler.InlineData>(
                    ctx.Resources.Product_Edit( ctx.Locale ),
                    new EditProductButtonHandler.InlineData() { ProductId = product.Id } )
                .AddButton<RemoveProductButtonHandler, RemoveProductButtonHandler.InlineData>(
                    ctx.Resources.Product_Remove( ctx.Locale ),
                    new RemoveProductButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<AddProductBatchButtonHandler, AddProductBatchButtonHandler.InlineData>(
                    ctx.Resources.Batch_Buy( ctx.Locale ),
                    new AddProductBatchButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<RemoveProductBatchButtonHandler, RemoveProductBatchButtonHandler.InlineData>(
                    ctx.Resources.Batch_Use( ctx.Locale ),
                    new RemoveProductBatchButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<SetProductBatchCountButtonHandler, SetProductBatchCountButtonHandler.InlineData>(
                    ctx.Resources.Batch_SetCount( ctx.Locale ),
                    new SetProductBatchCountButtonHandler.InlineData() { ProductId = product.Id } )
                .AddNewRow()
                .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) )
                .AddNewRow()
                .AddButton<ListProductsGroupButtonHandler, ListProductsGroupButtonHandler.InlineData>(
                    ctx.Resources.Product_BackToGroup( ctx.Resources.TranslateGroup( product.GroupType, ctx.Locale ), ctx.Locale ),
                    new ListProductsGroupButtonHandler.InlineData()
                    {
                        GroupType = product.GroupType,
                    } ),
            token );
    }
}