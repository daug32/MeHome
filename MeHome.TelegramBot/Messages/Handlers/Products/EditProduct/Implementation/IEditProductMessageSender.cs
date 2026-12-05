using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

public interface IEditProductMessageSender
{
    Task SendMessageAsync( TelegramContext ctx, Product product, string? customMessage, CancellationToken token );
}
