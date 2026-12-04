using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._4_FillActualCount;

public class StepHandler : IStepHandler
{
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IConfirmProductCreationService _confirmProductCreationService;

    public StepHandler(
        IDraftService draftService, 
        ICreateProductStateCancellationService createProductStateCancellationService,
        IConfirmProductCreationService confirmProductCreationService )
    {
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
        _confirmProductCreationService = confirmProductCreationService;
    }

    public async Task ProcessStepAsync( decimal actualCount, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.CreateProduct, token );
        CreateProductDraft? prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }
        
        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingConfirmation;
        var productDraft = new CreateProductDraft()
        {
            Name = prevProductDraft.Name,
            ExpirationDays = prevProductDraft.ExpirationDays,
            RequiredCount = prevProductDraft.RequiredCount,
            ActualCount = actualCount,
        };

        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, productDraft, token );

        await _confirmProductCreationService.SendMessageAsync( productDraft, null, ctx, token );
    }
}

