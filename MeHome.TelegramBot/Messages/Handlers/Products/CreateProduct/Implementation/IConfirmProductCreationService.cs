using MeHome.Application.Drafts.Datas;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

public interface IConfirmProductCreationService
{
    Task SendMessageAsync( CreateProductDraft productDraft, string? customMessage, TelegramContext ctx,
        CancellationToken token );
}
