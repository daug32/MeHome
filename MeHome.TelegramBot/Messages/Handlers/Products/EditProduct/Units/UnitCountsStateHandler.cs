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

public class UnitCountsStateHandler(
    IDraftRepository draftRepository, IDraftService drafts, IProductRepository products,
    IProductBatchRepository batches, IEditProductMessageSender card ) : IBotStateHandler
{
    public TelegramUserState State => TelegramUserState.UpdateProduct_WaitingUnitCounts;

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        long userId = ctx.UserModel.User.Id;
        var draft = await draftRepository.FirstOrDefaultActiveAsync( userId, DraftType.ChangeProductUnit, token );
        var change = drafts.DeserializeDraft<ChangeProductUnitDraft>( draft );
        if ( draft == null || change == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Draft_NotFound( ctx.Locale ), token );
            return;
        }
        if ( ctx.UpdateDto.Id == change.LastUpdateId )
        {
            return;
        }

        var product = await products.SingleOrDefaultAsync( x => x.Id == change.ProductId, token );
        if ( product == null || product.Unit == change.NewUnit )
        {
            ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
            await drafts.CompleteDraftAsync( userId, draft, token );
            if ( product == null )
            {
                await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Product_NotFound( ctx.Locale ), token );
                return;
            }
            await ChangeUnitButtonHandler.SelectAsync( ctx, product, token );
            return;
        }
        var activeBatches = await batches.FindAsync( x => x.ProductId == product.Id && x.Count > 0, token );
        decimal total = activeBatches.Sum( x => x.Count );
        if ( product.Unit != change.OriginalUnit || total != change.OriginalCount )
        {
            change.OriginalUnit = product.Unit;
            change.OriginalCount = total;
            change.NewCount = null;
            await drafts.UpdateDraft( userId, draft, change, token );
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
            await drafts.UpdateDraft( userId, draft, change, token );
            await ctx.SendMessageWithCancelButtonAsync( requiredPrompt, token );
            return;
        }

        var replacement = product.ChangeUnit( change.NewUnit, change.NewCount.Value, count, activeBatches );
        await batches.AddAsync( replacement, token );
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await drafts.CompleteDraftAsync( userId, draft, token );
        await card.SendMessageAsync( ctx, product, null, token );
    }
}
