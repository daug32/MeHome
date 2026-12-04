using MeHome.Entities.Products;

namespace MeHome.TelegramBot.Messages.Common;

public interface IProductPrinter
{
    public string CreateMessage( Product product, decimal actualCount, string locale );
}