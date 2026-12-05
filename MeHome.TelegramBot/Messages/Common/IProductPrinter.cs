using MeHome.Entities.Products;

namespace MeHome.TelegramBot.Messages.Common;

public interface IProductPrinter
{
    string CreateMessage( Product product, decimal actualCount, string locale );
}
