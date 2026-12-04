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
                "Продукт не найден",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        decimal actualCount = await _productBatchRepository.CountAvailableProductsAsync( product.Id, token );

        await ctx.SendMessage(
            $"Выберите, что хотите изменить:\n{_productPrinter.CreateMessage( product, actualCount )}",
            keyboard => keyboard
                .AddButton<EditProductNameButtonHandler, EditProductNameButtonHandler.InlineData>(
                    "Название",
                    new EditProductNameButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddButton<EditProductExpirationDaysButtonHandler, EditProductExpirationDaysButtonHandler.InlineData>(
                    "Дни до порчи",
                    new EditProductExpirationDaysButtonHandler.InlineData()
                    {
                        ProductId = product.Id,
                    } )
                .AddButton<EditProductRequiredCountButtonHandler, EditProductRequiredCountButtonHandler.InlineData>(
                    "Желаемый запас",
                    new EditProductRequiredCountButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddNewRow()
                .AddButton<EditProductGroupTypeSelectorButtonHandler, EditProductGroupTypeSelectorButtonHandler.InlineData>( 
                    "Группу",
                    new EditProductGroupTypeSelectorButtonHandler.InlineData()
                    {
                        ProductId = product.Id
                    } )
                .AddNewRow()
                .AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
            token );
    }
}