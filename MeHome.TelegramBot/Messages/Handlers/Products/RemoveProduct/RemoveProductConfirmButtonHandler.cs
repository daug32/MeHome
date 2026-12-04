using MeHome.Application.DataAccess;
using MeHome.Application.Products;
using MeHome.Application.Users.Services;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProduct;

public class RemoveProductConfirmButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IProductRepository _productRepository;
    private readonly IUserActionLoggerService _userActionLoggerService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISendProductsListService _sendProductsListService;

    public RemoveProductConfirmButtonHandler( 
        IProductRepository productRepository, 
        IUserActionLoggerService userActionLoggerService,
        IUnitOfWork unitOfWork, 
        ISendProductsListService sendProductsListService )
    {
        _productRepository = productRepository;
        _userActionLoggerService = userActionLoggerService;
        _unitOfWork = unitOfWork;
        _sendProductsListService = sendProductsListService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? productInlineData ) )
        {
            await SendProductIsAlreadyDeletedMessageAsync( ctx, token );
            return;
        }

        Product? product = await _productRepository.FirstOrDefaultAsync(
            x => x.Id == productInlineData.ProductId,
            token );
        if ( product is null )
        {
            await SendProductIsAlreadyDeletedMessageAsync( ctx, token );
            return;
        }
        
        _productRepository.Remove( product );
        await _userActionLoggerService.LogProductRemovedAsync( ctx.UserModel.User.Id, product, token );
        await _unitOfWork.SaveChangesAsync( token );

        await _sendProductsListService.SendProductsListAsync( 
            ctx, 
            ctx.Resources.Remove_Completed( product.GetPrettyName(), ctx.Locale ),
            token );
    }

    private Task SendProductIsAlreadyDeletedMessageAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage( 
            ctx.Resources.Remove_AlreadyDeleted( ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}