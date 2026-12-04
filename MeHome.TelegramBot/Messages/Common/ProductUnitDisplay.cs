using System.Globalization;
using MeHome.Entities.Products;
using MeHome.Resources;

namespace MeHome.TelegramBot.Messages.Common;

public static class ProductUnitDisplay
{
    public static string Symbol( this ITelegramBotResource resources, ProductUnit unit, string locale ) => unit switch
    {
        ProductUnit.Piece => resources.Unit_Piece( locale ),
        ProductUnit.Milliliter => resources.Unit_Milliliter( locale ),
        ProductUnit.Gram => resources.Unit_Gram( locale ),
        _ => throw new ArgumentOutOfRangeException( nameof( unit ) )
    };

    public static string Label( this ITelegramBotResource resources, ProductUnit unit, string locale ) => unit switch
    {
        ProductUnit.Piece => resources.Unit_PieceLabel( locale ),
        ProductUnit.Milliliter => resources.Unit_MilliliterLabel( locale ),
        ProductUnit.Gram => resources.Unit_GramLabel( locale ),
        _ => throw new ArgumentOutOfRangeException( nameof( unit ) )
    };

    public static string Quantity( this ITelegramBotResource resources, decimal value, ProductUnit unit, string locale )
    {
        string number = value.ToString( "0.############################", CultureInfo.GetCultureInfo( locale ) );
        return $"{number} {resources.Symbol( unit, locale )}";
    }
}
