using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct;

namespace MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

public class SendProductsListService : ISendProductsListService
{
    private readonly IProductRepository _productRepository;

    public SendProductsListService( IProductRepository productRepository )
    {
        _productRepository = productRepository;
    }

    public async Task SendProductsListAsync( TelegramContext ctx, string message, CancellationToken token )
    {
        List<Product> products = await _productRepository.GetAllAsync( token );

        var currentRow = new List<string>();

        ProductGroupType[] groups = Enum.GetValues<ProductGroupType>();

        await ctx.SendMessage(
            message,
            keyboard =>
            {
                foreach ( ProductGroupType groupType in groups.OrderBy( ProductGroupTypeDisplay.GetSortingOrder ) )
                {
                    if ( products.All( x => x.GroupType != groupType ) )
                    {
                        continue;
                    }

                    string translation = ctx.Resources.TranslateGroup( groupType, ctx.Locale );
                    if ( currentRow.Sum( x => x.Length ) + translation.Length > 28
                        || currentRow.Count > 2 )
                    {
                        keyboard.AddNewRow();
                        currentRow.Clear();
                    }

                    keyboard.AddButton<
                        ListProductsGroupButtonHandler,
                        ListProductsGroupButtonHandler.InlineData>(
                        translation,
                        new ListProductsGroupButtonHandler.InlineData()
                        {
                            GroupType = groupType
                        } );
                    currentRow.Add( translation );
                }

                keyboard.AddNewRow().AddButton<ProductSearchButtonHandler>( ctx.Resources.Products_Search( ctx.Locale ) );
                keyboard.AddNewRow().AddButton<CreateProductButtonHandler>( ctx.Resources.Products_Add( ctx.Locale ) );
                keyboard.AddNewRow().AddButton<MenuButtonHandler>( ctx.Resources.Menu_BackToMenu( ctx.Locale ) );

                return keyboard;
            },
            token );
    }
}
