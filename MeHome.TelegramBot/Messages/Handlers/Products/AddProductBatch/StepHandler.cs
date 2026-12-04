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
    private readonly IDraftService _draftService;
    private readonly IProductRepository _productRepository;
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IEditProductCancellationService _editProductBatchCancellationService;
    private readonly IUnitOfWork _unitOfWork;

    public StepHandler( 
        IDraftService draftService, 
        IProductRepository productRepository, 
        IProductBatchRepository productBatchRepository,
        ISendProductsListService sendProductsListService,
        IEditProductCancellationService editProductBatchCancellationService, 
        IUnitOfWork unitOfWork )
    {
        _draftService = draftService;
        _productRepository = productRepository;
        _productBatchRepository = productBatchRepository;
        _sendProductsListService = sendProductsListService;
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( decimal addCount, TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.AddProductBatch, token );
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
            ctx.Resources.Batch_Added( batch.Count, product.GetPrettyName(), ctx.Locale ),
            token );
    }
}