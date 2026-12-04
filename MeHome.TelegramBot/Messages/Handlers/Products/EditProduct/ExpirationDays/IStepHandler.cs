using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.ExpirationDays;

public interface IStepHandler
{
    public Task ProcessStepAsync( int newExpirationDays, TelegramContext ctx, CancellationToken token );
}