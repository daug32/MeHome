using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.ExpirationDays;

public class StepHandler : IStepHandler
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IEditProductMessageSender _editProductMessageSender;
    private readonly IEditProductCancellationService _editProductCancellationService;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StepHandler( 
        IDraftRepository draftRepository,
        IDraftService draftService, 
        IEditProductMessageSender editProductMessageSender, 
        IEditProductCancellationService editProductCancellationService,
        IProductRepository productRepository, 
        IUnitOfWork unitOfWork )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _editProductMessageSender = editProductMessageSender;
        _editProductCancellationService = editProductCancellationService;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( int newExpirationDays, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.UpdateProduct, token );
        UpdateProductDraft? prevProductDraft = _draftService.DeserializeDraft<UpdateProductDraft>( draft );
        Product? product = prevProductDraft == null
            ? null
            : await _productRepository.SingleOrDefaultAsync(
                x => x.Id == prevProductDraft.ProductId,
                token );
        
        if ( product is null )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        product.Update( new UpdateProductCommand(
            product.Name,
            newExpirationDays,
            product.RequiredCount,
            product.GroupType ) );
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        await _unitOfWork.SaveChangesAsync( token );

        await _editProductMessageSender.SendMessageAsync(
            ctx,
            product,
            ctx.Resources.Edit_ExpirationDaysChanged( ctx.Locale ),
            token );
    }
}
