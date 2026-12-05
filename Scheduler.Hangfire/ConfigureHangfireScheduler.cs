using System.Data.Common;
using Hangfire;
using Hangfire.Storage.SQLite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scheduler.Hangfire.Implementation;
using Scheduler.Hangfire.Implementation.RecurringTasks;
using Scheduler.Hangfire.Implementation.Tasks;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire;

/// <summary>Общая конфигурация Hangfire для обработчика заданий и дашборда.</summary>
public static class ConfigureHangfireScheduler
{
    /// <summary>Подключает хранилище заданий SQLite и задаёт правила сериализации и повторных попыток.</summary>
    public static IServiceCollection AddHangfireScheduler( this IServiceCollection services, IConfiguration configuration )
    {
        var connection = new DbConnectionStringBuilder { ConnectionString = configuration.GetConnectionString( "Hangfire" ) };
        if ( connection.Count != 1 || !connection.TryGetValue( "Data Source", out object? value )
            || value is not string configuredPath || String.IsNullOrWhiteSpace( configuredPath ) )
        {
            throw new InvalidOperationException( "ConnectionStrings:Hangfire must specify a database file using Data Source." );
        }

        string dataDirectory = Environment.GetFolderPath( Environment.SpecialFolder.LocalApplicationData );
        string databasePath = Path.GetFullPath( configuredPath, dataDirectory );
        Directory.CreateDirectory( Path.GetDirectoryName( databasePath )! );

        services.AddHangfire( config => config
            .SetDataCompatibilityLevel( CompatibilityLevel.Version_170 )
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseFilter( new AutomaticRetryAttribute { Attempts = 2, DelaysInSeconds = [ 60, 300 ] } )
            .UseSQLiteStorage( databasePath ) );

        services.AddScoped<ITaskScheduler, HangfireScheduler>();
        services.AddScoped<ITaskRemover, TaskRemover>();
        services.AddScoped<ITaskExecutor, TaskExecutor>();
        services.AddScoped<IRecurringTaskExecutor, RecurringTaskExecutor>();
        return services;
    }
}
