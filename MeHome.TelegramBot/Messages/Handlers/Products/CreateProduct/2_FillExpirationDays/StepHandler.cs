using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public class StepHandler : IStepHandler
{
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IDraftService _draftService;
    private readonly IProductRepository _productsRepository;

    public StepHandler(
        ICreateProductStateCancellationService createProductStateCancellationService,
        IDraftService draftService, 
        IProductRepository productsRepository )
    {
        _createProductStateCancellationService = createProductStateCancellationService;
        _draftService = draftService;
        _productsRepository = productsRepository;
    }

    public async Task ProcessStepAsync( int productExpirationDays, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.CreateProduct, token );
        CreateProductDraft? prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductRequiredCount;
        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, new CreateProductDraft()
        {
            Name = prevProductDraft.Name, 
            ExpirationDays = productExpirationDays
        }, token );

        HashSet<decimal> mostPopularRequiredCounts = await GetMostPopularRequiredCountAsync( token );
        
        await ctx.SendMessage( 
            BuildMessage(),
            keyboard =>
            {
                foreach ( decimal requiredCount  in mostPopularRequiredCounts.OrderBy( x => x ) )
                {
                    keyboard.AddButton<
                        _3_FillRequiredCount.ButtonHandler,
                        _3_FillRequiredCount.ButtonHandler.InlineData>(
                        PrettyPrinter.Print( requiredCount ),
                        new _3_FillRequiredCount.ButtonHandler.InlineData()
                        {
                            RequiredCount = requiredCount
                        } );
                }
                
                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( "« Назад к продуктам" );
            },
            token );
    }

    private async Task<HashSet<decimal>> GetMostPopularRequiredCountAsync( CancellationToken token )
    {
        List<decimal> result = await _productsRepository.GetMostPopularRequiredCountAsync( token );
        result.Add( 0 );
        return result.ToHashSet();
    }

    private static string BuildMessage()
    {
        return 
            "Какое желаемое число продуктов нужно иметь в запасе?" +
            "\nВведите 0, если число этих продуктов не важно";
    }
}