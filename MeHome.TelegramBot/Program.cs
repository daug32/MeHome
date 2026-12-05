using Common.Configuration;
using Common.Configuration.Helpers;
using Hangfire;
using MeHome.Application;
using MeHome.DataAccess.SQLite;
using Scheduler.Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MeHome.TelegramBot;

internal static class Program
{
    public static async Task Main( string[] args )
    {
        try
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder( args );
            builder.ConfigureContainer(
                new DefaultServiceProviderFactory(
                    new ServiceProviderOptions
                    {
                        ValidateOnBuild = true, 
                        ValidateScopes = true
                    } ) );

            builder.Configuration.AddCommonConfiguration();

            builder.Services
                .AddConfigurations( builder.Configuration )
                .AddApplication()
                .AddDataAccess( builder.Configuration )
                .AddHangfireScheduler( builder.Configuration )
                .AddHangfireServer()
                .AddTelegram( builder.Configuration );

            using IHost host = builder.Build();

            using ( IServiceScope scope = host.Services.CreateScope() )
            {
                scope.ServiceProvider.GetRequiredService<Scheduler.Interfaces.ITaskScheduler>()
                    .AddRecurringTask<Services.ShoppingReminderTask>( "default", "* * * * *" );
            }

            await host.RunAsync();
        }
        catch ( Exception exception )
        {
            await Console.Error.WriteLineAsync( exception.Message );
            Environment.ExitCode = 1;
        }
    }
}
