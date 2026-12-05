using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;

public class AddProductBatchButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IEditProductBatchCancellationService _editProductBatchCancellationService;
    private readonly IProductRepository _productRepository;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public AddProductBatchButtonHandler( 
        IProductRepository productRepository,
        IUnitOfWork unitOfWork, 
        IDraftService draftService, 
        IEditProductBatchCancellationService editProductBatchCancellationService )
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _draftService = draftService;
        _editProductBatchCancellationService = editProductBatchCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        Product? product = await _productRepository.SingleOrDefaultAsync( x => x.Id == data.ProductId, token );
        if ( product == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Product_NotFound( ctx.Locale ), token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.ProductBatch_WaitingAdditionCount;
        Draft draft = await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.AddProductBatch,
            new AddProductBatchDraft()
            {
                Unit = product.Unit,
                ProductId = data.ProductId,
            },
            token );
        await _unitOfWork.SaveChangesAsync( token );

        HashSet<decimal> examples = GetBuyProductsCountsExamples();

        await ctx.SendMessage(
            ctx.Resources.Batch_PurchasedCountPrompt( ctx.Resources.Symbol( product.Unit, ctx.Locale ), ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal example in examples.OrderBy( x => x ) )
                {
                    keyboard.AddButton<PreselectedExampleButtonHandler, PreselectedExampleButtonHandler.InlineData>(
                        ctx.Resources.Quantity( example, product.Unit, ctx.Locale ),
                        new PreselectedExampleButtonHandler.InlineData()
                        {
                            DraftId = draft.Id,
                            AddCount = example
                        } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            },
            token );
    }

    private static HashSet<decimal> GetBuyProductsCountsExamples()
    {
        return
        [
            0,
            1,
            2,
            4
        ];
    }
}
