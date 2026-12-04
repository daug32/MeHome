using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

public class RemoveProductBatchByDateStateHandler : IBotStateHandler
{
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IProductRepository _productRepository;

    public TelegramUserState State { get; } = TelegramUserState.ProductBatch_WaitingRemovingCount;

    public RemoveProductBatchByDateStateHandler(
        IDraftRepository draftRepository,
        IDraftService draftService,
        IProductBatchRepository productBatchRepository,
        IUnitOfWork unitOfWork, 
        ISendProductsListService sendProductsListService, 
        IProductRepository productRepository )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _productBatchRepository = productBatchRepository;
        _unitOfWork = unitOfWork;
        _sendProductsListService = sendProductsListService;
        _productRepository = productRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.RemoveProductBatch, token );
        RemoveProductBatchDraft? batchDraft = _draftService.DeserializeDraft<RemoveProductBatchDraft>( draft );
        ProductBatch? batch = batchDraft == null
            ? null
            : await _productBatchRepository.SingleOrDefaultAsync(
                x => x.Id == batchDraft.BatchId && x.Count > 0,
                token );
        if ( batch is null )
        {
            await ctx.SendMessage(
                ctx.Resources.Batch_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        string strCount = ctx.Message;
        if ( String.IsNullOrWhiteSpace( strCount ) )
        {
            await ctx.SendMessage( 
                ctx.Resources.Batch_EnterUsedCount( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( !ProductQuantityParser.TryParse( strCount, out decimal count ) )
        {
            await ctx.SendMessage(
                ctx.Resources.Validation_NotNumber( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( count < 0 )
        {
            await ctx.SendMessage( 
                ctx.Resources.Validation_InvalidCount( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        decimal usedCount = Math.Min( count, Math.Max( batch.Count, 0 ) );
        batch.Count -= usedCount;
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        await _unitOfWork.SaveChangesAsync( token );

        Product? product = await _productRepository.SingleOrDefaultAsync(
            x => x.Id == batch.ProductId,
            token );

        decimal availableProducts = await _productBatchRepository.CountAvailableProductsAsync( product.Id, token );

        await _sendProductsListService.SendProductsListAsync(
            ctx,
            ctx.Resources.Batch_Used( ctx.Resources.Quantity( usedCount, product.Unit, ctx.Locale ), product.GetPrettyName(), ctx.Resources.Quantity( availableProducts, product.Unit, ctx.Locale ), ctx.Locale ),
            token );
    }
}
