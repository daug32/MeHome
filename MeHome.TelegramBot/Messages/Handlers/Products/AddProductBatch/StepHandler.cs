using MeHome.TelegramBot.Messages.Common;
using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;

public class StepHandler : IStepHandler
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IProductRepository _productRepository;
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IEditProductCancellationService _editProductBatchCancellationService;
    private readonly IUnitOfWork _unitOfWork;

    public StepHandler( 
        IDraftRepository draftRepository,
        IDraftService draftService, 
        IProductRepository productRepository, 
        IProductBatchRepository productBatchRepository,
        ISendProductsListService sendProductsListService,
        IEditProductCancellationService editProductBatchCancellationService, 
        IUnitOfWork unitOfWork )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _productRepository = productRepository;
        _productBatchRepository = productBatchRepository;
        _sendProductsListService = sendProductsListService;
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( decimal addCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.AddProductBatch, token );
        if ( expectedDraftId.HasValue && draft?.Id != expectedDraftId )
        {
            return;
        }
        AddProductBatchDraft? batchDraft = _draftService.DeserializeDraft<AddProductBatchDraft>( draft );
        Product? product = batchDraft == null
            ? null
            : await _productRepository.SingleOrDefaultAsync(
                x => x.Id == batchDraft.ProductId,
                token );
        if ( product is null )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        if ( product.Unit != batchDraft!.Unit )
        {
            ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
            await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft!, token );
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Unit_Changed( ctx.Locale ), token );
            return;
        }

        ProductBatch? batch = await _productBatchRepository.GetNearestByTimeBatchAsync( product.Id, token );
        if ( batch != null )
        {
            batch.Update( new SetProductBatchCountCommand( batch.Count + addCount ) );
        }
        else
        {
            batch = new ProductBatch( product.Id, addCount );
            await _productBatchRepository.AddAsync( batch, token );
        }
        
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        await _unitOfWork.SaveChangesAsync( token );

        await _sendProductsListService.SendProductsListAsync(
            ctx,
            ctx.Resources.Batch_Added( ctx.Resources.Quantity( addCount, product.Unit, ctx.Locale ), product.GetPrettyName(), ctx.Locale ),
            token );
    }
}