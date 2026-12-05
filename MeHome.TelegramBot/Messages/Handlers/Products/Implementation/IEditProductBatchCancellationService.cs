using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

public interface IEditProductBatchCancellationService
{
    Task CancelAsync( TelegramContext ctx, bool sendMessage, CancellationToken token );
}
