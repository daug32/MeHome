using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

public interface IEditProductCancellationService
{
    Task CancelAsync( TelegramContext ctx, bool sendMessage, CancellationToken token );
}
