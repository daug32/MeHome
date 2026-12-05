using Common.Configuration.Helpers;
using Microsoft.Extensions.Configuration;

namespace MeHome.Migrations;

public static class MigrationConfiguration
{
    private const string ConnectionStringName = "MeHome";
    private const string DefaultConnectionString = "Data Source=mehome.db";

    public static IConfiguration Build()
    {
        foreach ( string basePath in GetCandidateBasePaths() )
        {
            if ( !File.Exists( Path.Combine( basePath, "appsettings.json" ) ) )
            {
                continue;
            }

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath( basePath )
                .AddJsonFile( "appsettings.json", false )
                .AddJsonFile( $"appsettings.{EnvironmentHelper.GetEnvironment()}.json", true )
                .Build();

            if ( !String.IsNullOrWhiteSpace( configuration.GetConnectionString( ConnectionStringName ) ) )
            {
                return configuration;
            }
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [ $"ConnectionStrings:{ConnectionStringName}" ] = DefaultConnectionString
                } )
            .Build();
    }

    private static IEnumerable<string> GetCandidateBasePaths()
    {
        List<string> basePaths = [ AppContext.BaseDirectory, Directory.GetCurrentDirectory() ];

        string? repositoryRoot = FindRepositoryRoot( Directory.GetCurrentDirectory() )
            ?? FindRepositoryRoot( AppContext.BaseDirectory );

        if ( repositoryRoot is not null )
        {
            basePaths.Add( Path.Combine( repositoryRoot, "Common.Configuration" ) );
            basePaths.Add( repositoryRoot );
        }

        return basePaths.Distinct( StringComparer.OrdinalIgnoreCase );
    }

    private static string? FindRepositoryRoot( string startPath )
    {
        DirectoryInfo? directory = new( startPath );

        while ( directory is not null )
        {
            if ( File.Exists( Path.Combine( directory.FullName, "MeHome.sln" ) ) )
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
