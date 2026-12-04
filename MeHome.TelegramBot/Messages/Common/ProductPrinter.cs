using MeHome.Resources;
using MeHome.Entities.Products;

namespace MeHome.TelegramBot.Messages.Common;

public class ProductPrinter( ITelegramBotResource resources ) : IProductPrinter
{
    public string CreateMessage( Product product, decimal actualCount, string locale )
    {
        return resources.Product_Card(
            product.GetPrettyName(),
            product.ExpirationDays,
            PrettyPrinter.Print( actualCount ),
            PrettyPrinter.Print( product.RequiredCount ),
            resources.TranslateGroup( product.GroupType, locale ),
            locale );
    }
}