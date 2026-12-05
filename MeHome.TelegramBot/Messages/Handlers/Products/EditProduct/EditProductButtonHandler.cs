using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.ExpirationDays;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.GroupTypes;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Names;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.RequiredCount;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct;

public class EditProductButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IProductRepository _productRepository;
    private readonly IProductPrinter _productPrinter;
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly IEditProductCancellationService _editProductCancellationService;

    public EditProductButtonHandler( 
        IProductRepository productRepository, 
        IProductPrinter productPrinter, 
        IProductBatchRepository productBatchRepository, IEditProductCancellationService editProductCancellationService )
    {
        _productRepository = productRepository;
        _productPrinter = productPrinter;
        _productBatchRepository = productBatchRepository;
        _editProductCancellationService = editProductCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        await _editProductCancellationService.CancelAsync( ctx, false, token );

        Product? product = additionalData.TryDeserialize( out InlineData? data )
            ? await _productRepository.SingleOrDefaultAsync(
                x => x.Id == data.ProductId,
                token )
            : null;
        if ( product is null )
        {
            await ctx.SendMessage(
                ctx.Resources.Product_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        decimal actualCount = await _productBatchRepository.CountAvailableProductsAsync( product.Id, token );

        await ctx.SendMessage(
            ctx.Resources.Edit_SelectField( _productPrinter.CreateMessage( product, actualCount, ctx.Locale ), ctx.Locale ),
            keyboard => keyboard
                .AddButton<EditProductNameButtonHandler, EditProductNameButtonHandler.InlineData>(
                    ctx.Resources.Edit_Name( ctx.Locale ),
                    new EditProductNameButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddButton<EditProductExpirationDaysButtonHandler, EditProductExpirationDaysButtonHandler.InlineData>(
                    ctx.Resources.Edit_ExpirationDays( ctx.Locale ),
                    new EditProductExpirationDaysButtonHandler.InlineData()
                    {
                        ProductId = product.Id,
                    } )
                .AddButton<EditProductRequiredCountButtonHandler, EditProductRequiredCountButtonHandler.InlineData>(
                    ctx.Resources.Edit_RequiredCount( ctx.Locale ),
                    new EditProductRequiredCountButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddNewRow()
                .AddButton<Units.ChangeUnitButtonHandler, Units.ChangeUnitButtonHandler.Selection>(
                    ctx.Resources.Unit_Edit( ctx.Locale ), new Units.ChangeUnitButtonHandler.Selection( product.Id ) )
                .AddButton<EditProductGroupTypeSelectorButtonHandler, EditProductGroupTypeSelectorButtonHandler.InlineData>(
                    ctx.Resources.Edit_Group( ctx.Locale ),
                    new EditProductGroupTypeSelectorButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddNewRow()
                .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}
