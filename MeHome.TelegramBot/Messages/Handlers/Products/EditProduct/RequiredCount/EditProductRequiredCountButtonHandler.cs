using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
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

        ctx.UserModel.TelegramUser.State = TelegramUserState.UpdateProduct_WaitingProductRequiredCount;
        await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.UpdateProduct, 
            new UpdateProductDraft()
            {
                ProductId = data.ProductId 
            }, 
            token );
        await _unitOfWork.SaveChangesAsync( token );

        HashSet<decimal> examples = await GetMostPopularRequiredCountAsync( token );

        await ctx.SendMessage(
            ctx.Resources.Edit_EnterRequiredCount( ctx.Locale ),
            keyboard =>
            {
                foreach ( decimal example in examples.OrderBy( x => x ) )
                {
                    keyboard.AddButton<PreselectedExampleButtonHandler, PreselectedExampleButtonHandler.InlineData>(
                        PrettyPrinter.Print( example ),
                        new PreselectedExampleButtonHandler.InlineData()
                        {
                            RequiredCount = example
                        } );
                }
                
                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_BackToList( ctx.Locale ) );
            },
            token );
    }

    public async Task<HashSet<decimal>> GetMostPopularRequiredCountAsync( CancellationToken token )
    {
        List<decimal> examples = await _productRepository.GetMostPopularRequiredCountAsync( token );
        examples.Add( 0 );
        return examples.ToHashSet();
    }
}