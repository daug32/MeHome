using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._2_FillExpirationDays;

public interface IStepHandler
{
    Task ProcessStepAsync( int productExpirationDays, TelegramContext ctx, CancellationToken token );
}
