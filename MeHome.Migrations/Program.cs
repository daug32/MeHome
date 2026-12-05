using Common.Configuration.Helpers;
using MeHome.DataAccess.SQLite;
using Microsoft.Extensions.Configuration;

namespace MeHome.Migrations;

internal static class Program
{
    public static async Task<int> Main()
    {
        try
        {
            IConfiguration configuration = MigrationConfiguration.Build();
            string connectionString = configuration.GetDatabaseConnectionString();

            Console.WriteLine( $"Database: {connectionString}" );

            await using MeHomeDbContext dbContext = new(
                DbContextOptionsFactory.Create( connectionString ) );

            await MigrationRunner.RunAsync( dbContext );

            return 0;
        }
        catch ( Exception exception )
        {
            Console.Error.WriteLine( exception.Message );

            return 1;
        }
    }
}
