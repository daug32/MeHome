using Microsoft.Extensions.Configuration;

namespace Common.Configuration.Helpers;

// ReSharper disable once InconsistentNaming
public static class IConfigurationBuilderExtensions
{
    public static IConfigurationBuilder AddCommonConfiguration( this IConfigurationBuilder configurationBuilder )
    {
        return configurationBuilder
            .SetBasePath( AppContext.BaseDirectory )
            .AddJsonFile( "appsettings.json", false, true )
            .AddJsonFile( $"appsettings.{EnvironmentHelper.GetEnvironment()}.json", true, true )
            .AddEnvironmentVariables();
    }
}
