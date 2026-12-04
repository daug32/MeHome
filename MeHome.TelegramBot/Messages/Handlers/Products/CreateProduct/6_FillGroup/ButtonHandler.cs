using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._6_FillGroup;

public class ButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public ProductGroupType GroupType { get; set; }
    }

    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly IConfirmProductCreationService _confirmProductCreationService;

    public ButtonHandler(
        IDraftRepository draftRepository,
        IDraftService draftService,
        ICreateProductStateCancellationService createProductStateCancellationService,
        IConfirmProductCreationService confirmProductCreationService )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
        _confirmProductCreationService = confirmProductCreationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( ctx.UserModel.TelegramUser.State != TelegramUserState.CreateProduct_WaitingConfirmation )
        {
            return;
        }
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }
        
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        CreateProductDraft? prevProductDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );
        if ( prevProductDraft is null )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }
        
        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingConfirmation;
        var productDraft = new CreateProductDraft()
        {
            Unit = prevProductDraft.Unit,
            Name = prevProductDraft.Name,
            ExpirationDays = prevProductDraft.ExpirationDays,
            RequiredCount = prevProductDraft.RequiredCount,
            ActualCount = prevProductDraft.ActualCount,
            GroupType = data.GroupType, 
        };

        await _draftService.UpdateDraft( ctx.UserModel.User.Id, draft, productDraft, token );
        await _confirmProductCreationService.SendMessageAsync( productDraft, null, ctx, token );
    }
}