using MeHome.Entities.Products;
using MeHome.Resources;

namespace MeHome.TelegramBot.Messages.Common;

public class ProductPrinter : IProductPrinter
{
    private readonly ITelegramBotResource _resources;

    public ProductPrinter( ITelegramBotResource resources )
    {
        _resources = resources;
    }

    public string CreateMessage( Product product, decimal actualCount, string locale )
    {
        return _resources.Product_Card(
            product.GetPrettyName(),
            product.ExpirationDays,
            _resources.Quantity( actualCount, product.Unit, locale ),
            _resources.Quantity( product.RequiredCount, product.Unit, locale ),
            _resources.TranslateGroup( product.GroupType, locale ),
            locale );
    }
}
