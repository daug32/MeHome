using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public class SelectUnitButtonHandler : ITelegramButtonHandler, IBotStateHandler
{
    private readonly IDraftRepository _drafts;
    private readonly IDraftService _service;
    private readonly IProductRepository _products;

    public SelectUnitButtonHandler(
        IDraftRepository drafts,
        IDraftService service,
        IProductRepository products )
    {
        _drafts = drafts;
        _service = service;
        _products = products;
    }

    public record Selection
    {
        public long DraftId { get; init; }
        public ProductUnit Unit { get; init; }

        public Selection( long DraftId, ProductUnit Unit )
        {
            this.DraftId = DraftId;
            this.Unit = Unit;
        }
    }

    public TelegramUserState State => TelegramUserState.CreateProduct_WaitingUnit;

    internal static Task PromptAsync( TelegramContext ctx, long draftId, CancellationToken token )
    {
        return ctx.SendMessage( ctx.Resources.Unit_Select( ctx.Locale ), keyboard =>
        {
            foreach ( ProductUnit unit in Enum.GetValues<ProductUnit>() )
            {
                keyboard.AddNewRow().AddButton<SelectUnitButtonHandler, Selection>(
                    ctx.Resources.Label( unit, ctx.Locale ), new Selection( draftId, unit ) );
            }
            return keyboard.AddNewRow().AddButton<ListProductsButtonHandler>( ctx.Resources.Common_Cancel( ctx.Locale ) );
        }, token );
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _drafts.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        if ( draft != null )
        {
            await PromptAsync( ctx, draft.Id, token );
        }
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback callback, CancellationToken token )
    {
        if ( ctx.UserModel.TelegramUser.State != State || !callback.TryDeserialize( out Selection? data ) || data == null || !Enum.IsDefined( data.Unit ) )
        {
            return;
        }
        Draft? draft = await _drafts.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        CreateProductDraft? creation = _service.DeserializeDraft<CreateProductDraft>( draft );
        if ( draft == null || creation == null || draft.Id != data.DraftId )
        {
            return;
        }
        creation.Unit = data.Unit;
        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductRequiredCount;
        await _service.UpdateDraft( ctx.UserModel.User.Id, draft, creation, token );

        List<decimal> suggestions = await _products.GetMostPopularRequiredCountAsync( data.Unit, token );

        await ctx.SendMessage(
            ctx.Resources.Unit_Required( ctx.Resources.Symbol( data.Unit, ctx.Locale ), ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal requiredCount in suggestions.Append( 0 ).Distinct().Order() )
                {
                    keyboard.AddButton<
                        _3_FillRequiredCount.ButtonHandler,
                        _3_FillRequiredCount.ButtonHandler.InlineData>(
                        ctx.Resources.Quantity( requiredCount, data.Unit, ctx.Locale ),
                        new _3_FillRequiredCount.ButtonHandler.InlineData()
                        {
                            DraftId = draft.Id,
                            RequiredCount = requiredCount
                        } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            },
            token );
    }

}
