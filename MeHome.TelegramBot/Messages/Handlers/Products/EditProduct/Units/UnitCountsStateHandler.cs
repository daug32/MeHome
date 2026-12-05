using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Units;

public class UnitCountsStateHandler : IBotStateHandler
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _drafts;
    private readonly IProductRepository _products;
    private readonly IProductBatchRepository _batches;
    private readonly IEditProductMessageSender _card;

    public UnitCountsStateHandler(
        IDraftRepository draftRepository,
        IDraftService drafts,
        IProductRepository products,
        IProductBatchRepository batches,
        IEditProductMessageSender card )
    {
        _draftRepository = draftRepository;
        _drafts = drafts;
        _products = products;
        _batches = batches;
        _card = card;
    }

    public TelegramUserState State => TelegramUserState.UpdateProduct_WaitingUnitCounts;

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        long userId = ctx.UserModel.User.Id;
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( userId, DraftType.ChangeProductUnit, token );
        ChangeProductUnitDraft? change = _drafts.DeserializeDraft<ChangeProductUnitDraft>( draft );
        if ( draft == null || change == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Draft_NotFound( ctx.Locale ), token );
            return;
        }
        if ( ctx.UpdateDto.Id == change.LastUpdateId )
        {
            return;
        }

        Product? product = await _products.SingleOrDefaultAsync( x => x.Id == change.ProductId, token );
        if ( product == null || product.Unit == change.NewUnit )
        {
            ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
            await _drafts.CompleteDraftAsync( userId, draft, token );
            if ( product == null )
            {
                await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Product_NotFound( ctx.Locale ), token );
                return;
            }
            await ChangeUnitButtonHandler.SelectAsync( ctx, product, token );
            return;
        }
        List<ProductBatch> activeBatches = await _batches.FindAsync( x => x.ProductId == product.Id && x.Count > 0, token );
        decimal total = activeBatches.Sum( x => x.Count );
        if ( product.Unit != change.OriginalUnit || total != change.OriginalCount )
        {
            change.OriginalUnit = product.Unit;
            change.OriginalCount = total;
            change.NewCount = null;
            await _drafts.UpdateDraft( userId, draft, change, token );
            await ctx.SendMessageWithCancelButtonAsync( ChangeUnitButtonHandler.ActualPrompt( ctx, change ), token );
            return;
        }

        string requiredPrompt = ctx.Resources.Unit_Required( ctx.Resources.Symbol( change.NewUnit, ctx.Locale ), ctx.Locale );
        if ( !ProductQuantityParser.TryParse( ctx.Message, out decimal count ) || count < 0 )
        {
            string prompt = change.NewCount.HasValue ? requiredPrompt : ChangeUnitButtonHandler.ActualPrompt( ctx, change );
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Validation_InvalidCount( ctx.Locale ) + "\n" + prompt, token );
            return;
        }
        if ( change.NewCount == null )
        {
            change.NewCount = count;
            change.LastUpdateId = ctx.UpdateDto.Id;
            await _drafts.UpdateDraft( userId, draft, change, token );
            await ctx.SendMessageWithCancelButtonAsync( requiredPrompt, token );
            return;
        }

        ProductBatch replacement = product.ChangeUnit( change.NewUnit, change.NewCount.Value, count, activeBatches );
        await _batches.AddAsync( replacement, token );
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _drafts.CompleteDraftAsync( userId, draft, token );
        await _card.SendMessageAsync( ctx, product, null, token );
    }
}
