using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._3_FillRequiredCount;

public interface IStepHandler
{
    Task ProcessStepAsync( decimal productRequiredCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null );
}
