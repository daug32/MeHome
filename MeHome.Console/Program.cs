using Common.Configuration;
using Common.Configuration.Helpers;
using MeHome.Application;
using MeHome.Console.Cli;
using MeHome.Console.UseCases;
using MeHome.DataAccess.SQLite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.Console;

internal static class Program
{
    public static async Task<int> Main( string[] args )
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddCommonConfiguration()
            .Build();

        using ServiceProvider serviceProvider = new ServiceCollection()
            .AddScoped<CliBuilder>()
            .AddConfigurations( configuration )
            .AddApplication()
            .AddUseCases()
            .AddDataAccess( configuration )
            .BuildServiceProvider();

        CliBuilder cliBuilder = serviceProvider.GetRequiredService<CliBuilder>();
        return await cliBuilder.Build().Parse( args ).InvokeAsync();
    }
}
