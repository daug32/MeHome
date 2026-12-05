using MeHome.Entities.Products;
using MeHome.Resources;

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
    public static string TranslateGroup( this ITelegramBotResource resources, ProductGroupType groupType, string locale )
    {
        return groupType switch
        {
            ProductGroupType.Other => resources.Group_Other( locale ),
            ProductGroupType.GroatsAndPasta => resources.Group_GroatsAndPasta( locale ),
            ProductGroupType.MilkBased => resources.Group_MilkBased( locale ),
            ProductGroupType.Spices => resources.Group_Spices( locale ),
            ProductGroupType.BakedGoods => resources.Group_BakedGoods( locale ),
            ProductGroupType.TeaAndCoffee => resources.Group_TeaAndCoffee( locale ),
            ProductGroupType.Meat => resources.Group_Meat( locale ),
            ProductGroupType.ButterBread => resources.Group_ButterBread( locale ),
            ProductGroupType.Fruits => resources.Group_Fruits( locale ),
            ProductGroupType.Vegetables => resources.Group_Vegetables( locale ),
            ProductGroupType.SelfCooked => resources.Group_SelfCooked( locale ),
            ProductGroupType.Sweets => resources.Group_Sweets( locale ),
            ProductGroupType.Pets => resources.Group_Pets( locale ),
            ProductGroupType.Sauces => resources.Group_Sauces( locale ),
            ProductGroupType.CannedGoods => resources.Group_CannedGoods( locale ),
            _ => throw new ArgumentOutOfRangeException( nameof( groupType ), groupType, null )
        };
    }
}
