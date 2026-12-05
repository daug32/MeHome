using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

public class SetProductBatchCountByDateStepHandler : ISetProductBatchCountByDateStepHandler
{
    private readonly IProductRepository _products;
    private readonly IProductBatchRepository _batches;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public SetProductBatchCountByDateStepHandler( IProductRepository products, IProductBatchRepository batches, IDraftService draftService, IUnitOfWork unitOfWork )
    {
        _products = products;
        _batches = batches;
        _draftService = draftService;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( long batchId, TelegramContext ctx, CancellationToken token )
    {
        ProductBatch? batch = await _batches.SingleOrDefaultAsync( x => x.Id == batchId && x.Count > 0, token );
        if ( batch == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Batch_NotFound( ctx.Locale ), token );
            return;
        }
        Product product = await _products.SingleAsync( x => x.Id == batch.ProductId, token );
        ctx.UserModel.TelegramUser.State = TelegramUserState.ProductBatch_WaitingSettingCount;
        await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.RemoveProductBatch,
            new RemoveProductBatchDraft()
            {
                BatchId = batchId,
            },
            token );
        await _unitOfWork.SaveChangesAsync( token );

        await ctx.SendMessage(
            ctx.Resources.Batch_RemainingCountPrompt( ctx.Resources.Symbol( product.Unit, ctx.Locale ), ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}
