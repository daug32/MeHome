using MeHome.Entities.Products;

namespace MeHome.TelegramBot.Messages.Common;

public static class ProductGroupTypeDisplay
{
    public static int GetSortingOrder( ProductGroupType groupType )
    {
        return groupType switch
        {
            ProductGroupType.MilkBased => 1,
            ProductGroupType.Sweets => 2,
            ProductGroupType.Pets => 3,
            ProductGroupType.SelfCooked => 3,
            ProductGroupType.Meat => 4,
            ProductGroupType.Fruits => 5,
            ProductGroupType.Vegetables => 6,
            ProductGroupType.ButterBread => 7,
            ProductGroupType.TeaAndCoffee => 8,
            ProductGroupType.GroatsAndPasta => 9,
            ProductGroupType.Spices => 10,
            ProductGroupType.BakedGoods => 11,
            ProductGroupType.Sauces => 12,
            ProductGroupType.CannedGoods => 13,
            ProductGroupType.Other => 14,
            _ => 15,
        };
    }
    public static string Translate( ProductGroupType groupType )
    {
        return groupType switch
        {
            ProductGroupType.Other => "Другое",
            ProductGroupType.GroatsAndPasta => "Крупы и Макароны",
            ProductGroupType.MilkBased => "Молочные продукты",
            ProductGroupType.Spices => "Специи",
            ProductGroupType.BakedGoods => "Специи для выпечки",
            ProductGroupType.TeaAndCoffee => "Чай и кофе",
            ProductGroupType.Meat => "Мясо",
            ProductGroupType.ButterBread => "Бутерброды",
            ProductGroupType.Fruits => "Фркуты",
            ProductGroupType.Vegetables => "Овощи",
            ProductGroupType.SelfCooked => "Домашнаяя еда",
            ProductGroupType.Sweets => "Сладости",
            ProductGroupType.Pets => "Животинки",
            ProductGroupType.Sauces => "Соусы",
            ProductGroupType.CannedGoods => "Консервы",
            _ => throw new ArgumentOutOfRangeException( nameof( groupType ), groupType, null )
        };
    }
}