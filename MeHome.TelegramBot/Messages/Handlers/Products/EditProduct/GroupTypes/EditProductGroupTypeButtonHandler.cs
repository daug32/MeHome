using MeHome.Application.DataAccess;
using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.GroupTypes;

public class EditProductGroupTypeButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
        public ProductGroupType GroupType { get; set; }
    }

    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEditProductMessageSender _editProductMessageSender;

    public EditProductGroupTypeButtonHandler( 
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IEditProductMessageSender editProductMessageSender )
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _editProductMessageSender = editProductMessageSender;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await ctx.SendMessage(
                ctx.Resources.Product_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        Product product = await _productRepository.SingleAsync( x => x.Id == data.ProductId, token );
        product.Update( new UpdateProductCommand( 
            product.Name,
            product.ExpirationDays,
            product.RequiredCount,
            data.GroupType ) );
        await _unitOfWork.SaveChangesAsync( token );
        
        await _editProductMessageSender.SendMessageAsync(
            ctx,
            product,
            ctx.Resources.Edit_GroupChanged( ctx.Locale ),
            token );
    }
}

