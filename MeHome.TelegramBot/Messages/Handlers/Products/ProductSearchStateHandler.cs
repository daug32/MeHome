using MeHome.Application.DataAccess;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products;

public class ProductSearchStateHandler : IBotStateHandler
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _unitOfWork;

    public ProductSearchStateHandler( IProductRepository products, IUnitOfWork unitOfWork )
    {
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public TelegramUserState State => TelegramUserState.WaitingProductSearchQuery;

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        var matches = ProductSearch.Find( ctx.Message, await _products.GetAllAsync( token ),
            group => ctx.Resources.TranslateGroup( group, ctx.Locale ) );
        if ( matches.Count == 0 )
        {
            await ctx.SendMessage( ctx.Resources.Products_SearchEmpty( ctx.Locale ),
                keyboard => keyboard.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ), token );
            return;
        }

        foreach ( Product[] page in matches.Chunk( 50 ) )
        {
            await ctx.SendMessage( ctx.Resources.Products_SearchResults( ctx.Locale ), keyboard =>
            {
                foreach ( Product product in page )
                {
                    keyboard.AddNewRow().AddButton<ShowProductCardButtonHandler, ShowProductCardButtonHandler.InlineData>(
                        product.GetPrettyName(), new ShowProductCardButtonHandler.InlineData { ProductId = product.Id } );
                }
                keyboard.AddNewRow().AddButton<ProductSearchButtonHandler>( ctx.Resources.Products_Search( ctx.Locale ) );
                return keyboard.AddNewRow().AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            }, token );
        }
        ctx.UserModel!.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
    }
}
