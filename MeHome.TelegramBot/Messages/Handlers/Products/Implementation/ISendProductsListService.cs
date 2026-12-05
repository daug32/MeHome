using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

public interface ISendProductsListService
{
    Task SendProductsListAsync( TelegramContext ctx, string message, CancellationToken token );
}
