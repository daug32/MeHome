using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public class StepHandler : IStepHandler
{
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;

    public StepHandler(
        ICreateProductStateCancellationService createProductStateCancellationService,
        IDraftRepository draftRepository,
        IDraftService draftService )
    {
        _createProductStateCancellationService = createProductStateCancellationService;
        _draftRepository = draftRepository;
        _draftService = draftService;
    }

    public async Task ProcessStepAsync( int productExpirationDays, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        CreateProductDraft? prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( draft is null || prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingUnit;
        prevProductDraft.ExpirationDays = productExpirationDays;
        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, prevProductDraft, token );

        await SelectUnitButtonHandler.PromptAsync( ctx, draft.Id, token );
    }
}
