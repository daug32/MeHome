using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products;

public class ListProductsGroupButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public ProductGroupType GroupType { get; set; }
    }

    private readonly IProductRepository _productRepository;
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IProductBatchRepository _productBatchRepository;

    public ListProductsGroupButtonHandler(
        IProductRepository productRepository,
        ISendProductsListService sendProductsListService,
        IProductBatchRepository productBatchRepository )
    {
        _productRepository = productRepository;
        _sendProductsListService = sendProductsListService;
        _productBatchRepository = productBatchRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _sendProductsListService.SendProductsListAsync( ctx, ctx.Resources.Products_Title( ctx.Locale ), token );
            return;
        }

        List<Product> products = await _productRepository.FindAsync(
            x => x.GroupType == data.GroupType,
            token );
        List<long> productIds = [ .. products.Select( x => x.Id ).Distinct() ];
        List<ProductBatch> batches = await _productBatchRepository.FindAsync(
            x => productIds.Contains( x.ProductId ) && x.Count > 0,
            token );

        await ctx.SendMessage(
            ctx.Resources.TranslateGroup( data.GroupType, ctx.Locale ),
            keyboard =>
            {
                var currentRow = new List<string>();

                foreach ( Product product in products.OrderBy( x => x.Name ) )
                {
                    List<ProductBatch> productBatches = [ .. batches.Where( x => x.ProductId == product.Id ) ];
                    decimal totalCount = productBatches.Sum( x => x.Count );
                    string strTotalCount = ctx.Resources.Quantity( totalCount, product.Unit, ctx.Locale );
                    string strRequiredCount = ctx.Resources.Quantity( product.RequiredCount, product.Unit, ctx.Locale );

                    string productTitle = ctx.Resources.Products_ListItem( product.GetPrettyName(), strTotalCount, strRequiredCount, ctx.Locale );

                    int totalRowLength = currentRow.Sum( x => x.Length );
                    if ( totalRowLength + productTitle.Length > 28 )
                    {
                        keyboard.AddNewRow();
                        currentRow.Clear();
                    }

                    keyboard.AddButton<ShowProductCardButtonHandler, ShowProductCardButtonHandler.InlineData>(
                        productTitle,
                        new ShowProductCardButtonHandler.InlineData()
                        {
                            ProductId = product.Id
                        } );

                    currentRow.Add( productTitle );
                }

                keyboard.AddNewRow().AddButton<CreateProductButtonHandler>( ctx.Resources.Products_Add( ctx.Locale ) );
                keyboard.AddNewRow().AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );

                return keyboard;
            },
            token );
    }
}
