namespace MeHome.TelegramBot.Messages.Common;

public static class PrettyPrinter
{
    public static string Print( decimal value )
    {
        return value.ToString( "G3" );
    }

    public static string Print( int value )
    {
        return value.ToString();
    }
}
