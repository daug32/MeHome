using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

public interface ISetProductBatchCountByDateStepHandler
{
    Task ProcessStepAsync( long batchId, TelegramContext ctx, CancellationToken token );
}
