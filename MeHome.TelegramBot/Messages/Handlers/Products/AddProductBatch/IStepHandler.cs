using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.AddProductBatch;

public interface IStepHandler
{
    Task ProcessStepAsync( decimal addCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null );
}
