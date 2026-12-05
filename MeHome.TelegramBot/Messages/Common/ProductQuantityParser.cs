using System.Globalization;

namespace MeHome.TelegramBot.Messages.Common;

internal static class ProductQuantityParser
{
    internal static bool TryParse( string text, out decimal quantity )
    {
        return Decimal.TryParse( text.Replace( ',', '.' ), NumberStyles.Number & ~NumberStyles.AllowThousands,
            CultureInfo.InvariantCulture, out quantity );
    }
}
