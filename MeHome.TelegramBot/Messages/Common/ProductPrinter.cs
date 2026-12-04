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
            resources.Quantity( actualCount, product.Unit, locale ),
            resources.Quantity( product.RequiredCount, product.Unit, locale ),
            resources.TranslateGroup( product.GroupType, locale ),
            locale );
    }
}