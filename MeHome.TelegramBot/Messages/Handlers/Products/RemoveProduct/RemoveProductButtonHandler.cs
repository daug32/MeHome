using MeHome.Application.Products;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProduct;

public class RemoveProductButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IProductRepository _productRepository;

    public RemoveProductButtonHandler( IProductRepository productRepository )
    {
        _productRepository = productRepository;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? productInlineData ) )
        {
            await SendProductIsAlreadyDeletedMessageAsync( ctx, token );
            return;
        }

        Product? product = await _productRepository.SingleOrDefaultAsync(
            x => x.Id == productInlineData.ProductId,
            token );
        if ( product is null )
        {
            await SendProductIsAlreadyDeletedMessageAsync( ctx, token );
            return;
        }

        string message =
            ctx.Resources.Remove_Confirm( product.GetPrettyName(), ctx.Locale );

        await ctx.SendMessage(
            message,
            x => x
                .AddButton<RemoveProductConfirmButtonHandler, RemoveProductConfirmButtonHandler.InlineData>( ctx.Resources.Common_Yes( ctx.Locale ), new RemoveProductConfirmButtonHandler.InlineData()
                {
                    ProductId = productInlineData!.ProductId
                } )
                .AddButton<ListProductsButtonHandler>( ctx.Resources.Common_No( ctx.Locale ) ),
            token );
    }

    private Task SendProductIsAlreadyDeletedMessageAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage( ctx.Resources.Remove_AlreadyDeleted( ctx.Locale ), token );
    }
}
