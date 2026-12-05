using System.Globalization;
using MeHome.Entities.Products;
using MeHome.Resources;

namespace MeHome.TelegramBot.Messages.Common;

/// <summary>Форматирует единицы измерения и количество продукта для сообщений бота.</summary>
public static class ProductUnitDisplay
{
    /// <summary>Возвращает краткое обозначение единицы для записи количества.</summary>
    public static string Symbol( this ITelegramBotResource resources, ProductUnit unit, string locale )
    {
        return unit switch
        {
            ProductUnit.Piece => resources.Unit_Piece( locale ),
            ProductUnit.Milliliter => resources.Unit_Milliliter( locale ),
            ProductUnit.Gram => resources.Unit_Gram( locale ),
            ProductUnit.Pack => resources.Unit_Pack( locale ),
            _ => throw new ArgumentOutOfRangeException( nameof( unit ) )
        };
    }

    /// <summary>Возвращает подпись кнопки выбора единицы.</summary>
    public static string Label( this ITelegramBotResource resources, ProductUnit unit, string locale )
    {
        return unit switch
        {
            ProductUnit.Piece => resources.Unit_PieceLabel( locale ),
            ProductUnit.Milliliter => resources.Unit_MilliliterLabel( locale ),
            ProductUnit.Gram => resources.Unit_GramLabel( locale ),
            ProductUnit.Pack => resources.Unit_PackLabel( locale ),
            _ => throw new ArgumentOutOfRangeException( nameof( unit ) )
        };
    }

    public static string Quantity( this ITelegramBotResource resources, decimal value, ProductUnit unit, string locale )
    {
        string number = value.ToString( "0.############################", CultureInfo.GetCultureInfo( locale ) );
        return $"{number} {resources.Symbol( unit, locale )}";
    }
}
