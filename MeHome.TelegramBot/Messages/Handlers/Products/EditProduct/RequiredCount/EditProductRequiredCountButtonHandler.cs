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
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.RequiredCount;

public class EditProductRequiredCountButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IUnitOfWork _unitOfWork;
    private readonly IDraftService _draftService;
    private readonly IEditProductCancellationService _editProductCancellationService;
    private readonly IProductRepository _productRepository;

    public EditProductRequiredCountButtonHandler( 
        IUnitOfWork unitOfWork,
        IDraftService draftService, 
        IEditProductCancellationService editProductCancellationService,
        IProductRepository productRepository )
    {
        _unitOfWork = unitOfWork;
        _draftService = draftService;
        _editProductCancellationService = editProductCancellationService;
        _productRepository = productRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        Product? product = await _productRepository.SingleOrDefaultAsync( x => x.Id == data.ProductId, token );
        if ( product == null )
        {
            await ctx.SendMessageWithCancelButtonAsync( ctx.Resources.Product_NotFound( ctx.Locale ), token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.UpdateProduct_WaitingProductRequiredCount;
        Draft draft = await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.UpdateProduct,
            new UpdateProductDraft()
            {
                Unit = product.Unit,
                ProductId = data.ProductId
            },
            token );
        await _unitOfWork.SaveChangesAsync( token );

        List<decimal> examples = await _productRepository.GetMostPopularRequiredCountAsync( product.Unit, token );

        await ctx.SendMessage(
            ctx.Resources.Unit_Required( ctx.Resources.Symbol( product.Unit, ctx.Locale ), ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal example in examples.Append( 0 ).Distinct().Order() )
                {
                    keyboard.AddButton<PreselectedExampleButtonHandler, PreselectedExampleButtonHandler.InlineData>(
                        ctx.Resources.Quantity( example, product.Unit, ctx.Locale ),
                        new PreselectedExampleButtonHandler.InlineData()
                        {
                            DraftId = draft.Id,
                            RequiredCount = example
                        } );
                }

                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_BackToList( ctx.Locale ) );
            },
            token );
    }

}
