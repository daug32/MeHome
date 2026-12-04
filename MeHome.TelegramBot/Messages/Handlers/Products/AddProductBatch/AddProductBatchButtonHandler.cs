using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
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
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public AddProductBatchButtonHandler( 
        IUnitOfWork unitOfWork, 
        IDraftService draftService, 
        IEditProductBatchCancellationService editProductBatchCancellationService )
    {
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

        ctx.UserModel.TelegramUser.State = TelegramUserState.ProductBatch_WaitingAdditionCount;
        await _draftService.CreateDraft( 
            ctx.UserModel.User.Id,
            DraftType.AddProductBatch, 
            new AddProductBatchDraft()
            {
                ProductId = data.ProductId,
            }, 
            token );
        await _unitOfWork.SaveChangesAsync( token );

        HashSet<decimal> examples = GetBuyProductsCountsExamples();

        await ctx.SendMessage( 
            ctx.Resources.Batch_PurchasedCountPrompt( ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal example in examples.OrderBy( x => x ) )
                {
                    keyboard.AddButton<PreselectedExampleButtonHandler, PreselectedExampleButtonHandler.InlineData>(
                        PrettyPrinter.Print( example ),
                        new PreselectedExampleButtonHandler.InlineData()
                        {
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