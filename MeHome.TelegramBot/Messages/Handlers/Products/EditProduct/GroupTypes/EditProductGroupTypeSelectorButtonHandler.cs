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
                ctx.Resources.Product_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        Product product = await _productRepository.SingleAsync( x => x.Id == data.ProductId, token );

        await ctx.SendMessage(
            ctx.Resources.Product_SelectGroup( product.Name, ctx.Locale ),
            keyboard =>
            {
                foreach ( ProductGroupType groupType in Enum.GetValues<ProductGroupType>().OrderBy( x => x ) )
                {
                    keyboard
                        .AddNewRow()
                        .AddButton<EditProductGroupTypeButtonHandler, EditProductGroupTypeButtonHandler.InlineData>(
                            ctx.Resources.TranslateGroup( groupType, ctx.Locale ),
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
