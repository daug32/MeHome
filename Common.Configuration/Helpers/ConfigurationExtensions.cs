using Microsoft.Extensions.Configuration;

namespace Common.Configuration.Helpers;

public static class ConfigurationExtensions
{
    public static TConfiguration GetConfigurationModel<TConfiguration>( this IConfiguration configuration )
        where TConfiguration : IConfigurationModel, new()
    {
        string sectionName = new TConfiguration().SectionName;

        var config = default( TConfiguration );

        try
        {
            config = configuration.GetRequiredSection( sectionName ).Get<TConfiguration>();
        }
        catch { }

        if ( config == null )
        {
            throw new ArgumentException( $"No configuration found with sectionName {sectionName}" );
        }

        return config;
    }

    public static string GetDatabaseConnectionString( this IConfiguration configuration )
    {
        string? dbConnectionString = configuration.GetConnectionString( "MeHome" );
        return String.IsNullOrWhiteSpace( dbConnectionString )
            ? throw new NullReferenceException( "ConnectionStrings.MeHome is empty" )
            : dbConnectionString;
    }
}
