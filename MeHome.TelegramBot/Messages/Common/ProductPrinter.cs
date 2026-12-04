using MeHome.Entities.Products;

namespace MeHome.TelegramBot.Messages.Common;

public class ProductPrinter : IProductPrinter
{
    public string CreateMessage( Product product, decimal actualCount )
    {
        return 
            $"* Название: {product.GetPrettyName()}" +
            $"\n* Дней до порчи: {product.ExpirationDays}" +
            $"\n* Запас: {PrettyPrinter.Print( actualCount )} из {PrettyPrinter.Print( product.RequiredCount )}" +
            $"\n* Группа: {ProductGroupTypeDisplay.Translate( product.GroupType )}";
    }
}