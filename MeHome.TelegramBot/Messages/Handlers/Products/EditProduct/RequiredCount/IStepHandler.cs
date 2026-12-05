using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.RequiredCount;

public interface IStepHandler
{
    Task ProcessStepAsync( decimal newRequiredCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null );
}
