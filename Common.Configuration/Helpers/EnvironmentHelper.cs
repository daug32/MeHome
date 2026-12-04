namespace Common.Configuration.Helpers;

public static class EnvironmentHelper
{
    public static bool IsProdEnvironment =>
        GetEnvironment().Equals( "prod", StringComparison.InvariantCultureIgnoreCase );

    public static string GetEnvironment()
    {
        return Environment.GetEnvironmentVariable( "ME_ENVIRONMENT" ) ?? string.Empty;
    }
}
