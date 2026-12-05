using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._4_FillActualCount;

public interface IStepHandler
{
    Task ProcessStepAsync( decimal actualCount, TelegramContext ctx, CancellationToken token, long? expectedDraftId = null );
}
