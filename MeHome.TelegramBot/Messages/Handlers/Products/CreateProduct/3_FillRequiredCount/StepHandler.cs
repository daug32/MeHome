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
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;

    public StepHandler( 
        IDraftRepository draftRepository,
        IDraftService draftService, 
        ICreateProductStateCancellationService createProductStateCancellationService )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
    }

    public async Task ProcessStepAsync( decimal productRequiredCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        if ( expectedDraftId.HasValue && draft?.Id != expectedDraftId )
        {
            return;
        }
        CreateProductDraft? prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductActualCount;
        var productDraft = new CreateProductDraft()
        {
            Unit = prevProductDraft.Unit,
            Name = prevProductDraft.Name,
            ExpirationDays = prevProductDraft.ExpirationDays,
            RequiredCount = productRequiredCount,
        };

        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, productDraft, token );

        HashSet<decimal> mostPopularActualCounts = GetMostPopularActualCounts();

        await ctx.SendMessage(
            ctx.Resources.Create_EnterActualCount( ctx.Resources.Symbol( productDraft.Unit, ctx.Locale ), ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal actualCount in mostPopularActualCounts.OrderBy( x => x ) )
                {
                    keyboard.AddButton<
                        _4_FillActualCount.ButtonHandler,
                        _4_FillActualCount.ButtonHandler.InlineData>(
                        ctx.Resources.Quantity( actualCount, productDraft.Unit, ctx.Locale ),
                        new _4_FillActualCount.ButtonHandler.InlineData()
                        {
                            DraftId = draft.Id,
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
