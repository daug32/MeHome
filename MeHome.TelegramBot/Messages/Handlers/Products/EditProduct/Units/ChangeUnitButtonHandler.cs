using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Units;

public class ChangeUnitButtonHandler : ITelegramButtonHandler
{
    private readonly IProductRepository _products;
    private readonly IProductBatchRepository _batches;
    private readonly IDraftService _drafts;
    private readonly IEditProductCancellationService _cancellation;

    public ChangeUnitButtonHandler(
        IProductRepository products,
        IProductBatchRepository batches,
        IDraftService drafts,
        IEditProductCancellationService cancellation )
    {
        _products = products;
        _batches = batches;
        _drafts = drafts;
        _cancellation = cancellation;
    }

    public record Selection
    {
        public long ProductId { get; init; }
        public ProductUnit? NewUnit { get; init; }

        public Selection( long ProductId, ProductUnit? NewUnit = null )
        {
            this.ProductId = ProductId;
            this.NewUnit = NewUnit;
        }

        public void Deconstruct( out long ProductId, out ProductUnit? NewUnit )
        {
            ProductId = this.ProductId;
            NewUnit = this.NewUnit;
        }
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback callback, CancellationToken token )
    {
        if ( !callback.TryDeserialize( out Selection? data ) || data == null )
        {
            return;
        }
        Product? product = await _products.SingleOrDefaultAsync( x => x.Id == data.ProductId, token );
        if ( product == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Product_NotFound( ctx.Locale ), token );
            return;
        }
        await _cancellation.CancelAsync( ctx, false, token );
        if ( data.NewUnit == null || data.NewUnit == product.Unit || !Enum.IsDefined( data.NewUnit.Value ) )
        {
            await SelectAsync( ctx, product, token );
            return;
        }

        var change = new ChangeProductUnitDraft
        {
            ProductId = product.Id,
            OriginalUnit = product.Unit,
            NewUnit = data.NewUnit.Value,
            OriginalCount = await _batches.CountAvailableProductsAsync( product.Id, token )
        };
        ctx.UserModel.TelegramUser.State = TelegramUserState.UpdateProduct_WaitingUnitCounts;
        await _drafts.CreateDraft( ctx.UserModel.User.Id, DraftType.ChangeProductUnit, change, token );
        await ctx.SendMessageWithCancelButtonAsync( ActualPrompt( ctx, change ), token );
    }

    internal static string ActualPrompt( TelegramContext ctx, ChangeProductUnitDraft change )
    {
        return ctx.Resources.Unit_Actual(
            ctx.Resources.Quantity( change.OriginalCount, change.OriginalUnit, ctx.Locale ),
            ctx.Resources.Symbol( change.NewUnit, ctx.Locale ), ctx.Locale );
    }

    internal static Task SelectAsync( TelegramContext ctx, Product product, CancellationToken token )
    {
        return ctx.SendMessage( ctx.Resources.Unit_Current( ctx.Resources.Label( product.Unit, ctx.Locale ), ctx.Locale ),
            keyboard =>
            {
                foreach ( ProductUnit unit in Enum.GetValues<ProductUnit>().Where( x => x != product.Unit ) )
                {
                    keyboard.AddNewRow().AddButton<ChangeUnitButtonHandler, Selection>(
                        ctx.Resources.Label( unit, ctx.Locale ), new Selection( product.Id, unit ) );
                }
                return keyboard.AddNewRow().AddButton<ListProductsButtonHandler>( ctx.Resources.Common_Cancel( ctx.Locale ) );
            }, token );
    }
}
