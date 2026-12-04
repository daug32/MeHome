using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._3_FillRequiredCount;

public class StepHandler : IStepHandler
{
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;

    public StepHandler( 
        IDraftService draftService, 
        ICreateProductStateCancellationService createProductStateCancellationService )
    {
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
    }

    public async Task ProcessStepAsync( decimal productRequiredCount, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.CreateProduct, token );
        var prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }
        
        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductActualCount;
        var productDraft = new CreateProductDraft()
        {
            Name = prevProductDraft.Name,
            ExpirationDays = prevProductDraft.ExpirationDays,
            RequiredCount = productRequiredCount,
        };

        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, productDraft, token );

        HashSet<decimal> mostPopularActualCounts = GetMostPopularActualCounts();

        await ctx.SendMessage(
            ctx.Resources.Create_EnterActualCount( ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal actualCount in mostPopularActualCounts.OrderBy( x => x ) )
                {
                    keyboard.AddButton<
                        _4_FillActualCount.ButtonHandler,
                        _4_FillActualCount.ButtonHandler.InlineData>(
                        PrettyPrinter.Print( actualCount ),
                        new _4_FillActualCount.ButtonHandler.InlineData()
                        {
                            ActualCount = actualCount
                        } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            },
        token );
    }

    private HashSet<decimal> GetMostPopularActualCounts()
    {
        return
        [
            0,
            1,
            2
        ];
    }
}