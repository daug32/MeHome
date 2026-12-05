using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

public interface IRemoveProductByDateStepHandler
{
    Task ProcessStepAsync( long batchId, TelegramContext ctx, CancellationToken token );
}
