using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._1_FillName;

public class CreateProductWaitingProductNameStateHandler : IBotStateHandler
{
    private readonly IDraftService _draftService;
    private readonly IProductRepository _productRepository;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;

    public TelegramUserState State { get; } = TelegramUserState.CreateProduct_WaitingProductName;

    public CreateProductWaitingProductNameStateHandler(
        IDraftService draftService,
        IProductRepository productRepository, 
        ICreateProductStateCancellationService createProductStateCancellationService )
    {
        _draftService = draftService;
        _productRepository = productRepository;
        _createProductStateCancellationService = createProductStateCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.CreateProduct, token );
        if ( draft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        string? productName = Product.SerializeName( ctx.Message );
        if ( String.IsNullOrWhiteSpace( productName ) )
        {
            await ctx.SendMessage( 
                "Нужно указать название продукта текстом", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        bool hasSameProduct = await _productRepository.AnyAsync( x => x.Name == productName, token );
        if ( hasSameProduct )
        {
            await ctx.SendMessage( 
                "Продукт с таким названием уже зарегистрирован", 
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductExpirationDays;
        await _draftService.UpdateDraft(
            ctx.UserModel.User.Id,
            draft, 
            new CreateProductDraft() { Name = productName }, 
            token );

        HashSet<int> mostUsedExpirationDays = await GetMostPopularExpirationDaysAsync( token );

        await ctx.SendMessage(
            BuildMessage(),
            keyboard =>
            {
                foreach ( int expirationDay in mostUsedExpirationDays.OrderBy( x => x ) )
                {
                    keyboard.AddButton<ButtonHandler, ButtonHandler.InlineData>(
                        expirationDay.ToString(),
                        new ButtonHandler.InlineData()
                        {
                            ExpirationDays = expirationDay
                        } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( "« Назад к продуктам" );
            },
            token );
    }

    private string BuildMessage()
    {
        string message = "За сколько дней испортится этот продукт?";
        return $"{message}\nВведите 0, если он не портится, как, например, высушенные специи";
    }

    private async Task<HashSet<int>> GetMostPopularExpirationDaysAsync( CancellationToken token )
    {
        List<int> result = await _productRepository.GetMostPopularExpirationDaysAsync( token );
        result.Add( 0 );
        return result.ToHashSet();
    }
}