using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

public interface ICreateProductStateCancellationService
{
    Task CancelProductCreationAsync( TelegramContext ctx, bool sendMessage, CancellationToken token );
}
