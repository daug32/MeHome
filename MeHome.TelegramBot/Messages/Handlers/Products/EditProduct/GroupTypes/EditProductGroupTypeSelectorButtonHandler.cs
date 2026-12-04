using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.GroupTypes;

public class EditProductGroupTypeSelectorButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IProductRepository _productRepository;

    public EditProductGroupTypeSelectorButtonHandler( IProductRepository productRepository )
    {
        _productRepository = productRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await ctx.SendMessage(
                "Продукт не найден",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        Product product = await _productRepository.SingleAsync( x => x.Id == data.ProductId, token );

        await ctx.SendMessage(
            $"Выберите группу для {product.Name}",
            keyboard =>
            {
                foreach ( ProductGroupType groupType in Enum.GetValues<ProductGroupType>().OrderBy( x => x ) )
                {
                    keyboard
                        .AddNewRow()
                        .AddButton<EditProductGroupTypeButtonHandler, EditProductGroupTypeButtonHandler.InlineData>(
                            ProductGroupTypeDisplay.Translate( groupType ),
                            new EditProductGroupTypeButtonHandler.InlineData()
                            {
                                ProductId = data.ProductId,
                                GroupType = groupType
                            } );
                }

                return keyboard;
            },
            token );
    }
}