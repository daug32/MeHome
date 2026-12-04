using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

namespace MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

public class SetProductBatchCountButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IEditProductBatchCancellationService _editProductBatchCancellationService;
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly ISetProductBatchCountByDateStepHandler _setProductBatchCountByDateStepHandler;

    public SetProductBatchCountButtonHandler( 
        IEditProductBatchCancellationService editProductBatchCancellationService,
        IProductBatchRepository productBatchRepository,
        ISetProductBatchCountByDateStepHandler setProductBatchCountByDateStepHandler )
    {
        _editProductBatchCancellationService = editProductBatchCancellationService;
        _productBatchRepository = productBatchRepository;
        _setProductBatchCountByDateStepHandler = setProductBatchCountByDateStepHandler;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductBatchCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        List<ProductBatch> batches = await _productBatchRepository.FindAsync(
            x => x.ProductId == data.ProductId && x.Count > 0,
            token );
        if ( batches.Count == 1 )
        {
            await _setProductBatchCountByDateStepHandler.ProcessStepAsync( batches.Single().Id, ctx, token );
            return;
        }

        await ctx.SendMessage( 
            ctx.Resources.Batch_SelectUsed( ctx.Locale ),
            keyboard =>
            {
                foreach ( ProductBatch batch in batches.OrderBy( x => x.AdditionDateTimeUtc ) )
                {
                    var btnText = batch.AdditionDateTimeUtc.ToString(
                        "ddddd: dd.MM.yyyy",
                        CultureInfoDictionary.Ru );

                    keyboard
                        .AddNewRow()
                        .AddButton<RemoveProductBatchByDateSelectDateButtonHandler,
                            SetProductBatchCountByDateSelectDateButtonHandler.InlineData>(
                            btnText,
                            new SetProductBatchCountByDateSelectDateButtonHandler.InlineData()
                            {
                                BatchId = batch.Id
                            } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            },
            token );
    }
}