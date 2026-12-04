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

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.ExpirationDays;

public class EditProductExpirationDaysButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IEditProductCancellationService _editProductCancellationService;
    private readonly IProductRepository _productRepository;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public EditProductExpirationDaysButtonHandler( 
        IEditProductCancellationService editProductCancellationService, 
        IDraftService draftService, 
        IUnitOfWork unitOfWork, 
        IProductRepository productRepository )
    {
        _editProductCancellationService = editProductCancellationService;
        _draftService = draftService;
        _unitOfWork = unitOfWork;
        _productRepository = productRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.UpdateProduct_WaitingProductExpirationDays;
        await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.UpdateProduct, 
            new UpdateProductDraft()
            {
                ProductId = data.ProductId 
            }, 
            token );
        await _unitOfWork.SaveChangesAsync( token );

        HashSet<int> examples = await GetMostPopularExpirationDaysExamplesAsync( token );
        
        await ctx.SendMessage(
            ctx.Resources.Edit_EnterExpirationDays( ctx.Locale ),
            keyboard =>
            {
                foreach ( int example in examples.OrderBy( x => x ) )
                {
                    keyboard.AddButton<PreselectedExampleButtonHandler, PreselectedExampleButtonHandler.InlineData>(
                        PrettyPrinter.Print( example ),
                        new PreselectedExampleButtonHandler.InlineData()
                        {
                            ExpirationDays = example
                        } );
                }
                
                return keyboard
                    .AddNewRow()
                    .AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) );
            },
            token );
    }

    private async Task<HashSet<int>> GetMostPopularExpirationDaysExamplesAsync( CancellationToken token )
    {
        List<int> mostPopularExpirationDays = await _productRepository.GetMostPopularExpirationDaysAsync( token );
        mostPopularExpirationDays.Add( 0 );
        return mostPopularExpirationDays.ToHashSet();
    }
}