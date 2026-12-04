using Common.Configuration.Configurations;
using Common.Configuration.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Configuration;

public static class ConfigureServices
{
    public static IServiceCollection AddConfigurations( this IServiceCollection serviceCollection, IConfiguration configuration )
    {
        serviceCollection.AddSingleton( configuration.GetConfigurationModel<TelegramConfiguration>() );
        return serviceCollection;
    }
}
