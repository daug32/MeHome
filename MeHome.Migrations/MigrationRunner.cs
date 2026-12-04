using MeHome.DataAccess.SQLite;
using Microsoft.EntityFrameworkCore;

namespace MeHome.Migrations;

public static class MigrationRunner
{
    public static async Task RunAsync( MeHomeDbContext dbContext )
    {
        IReadOnlyList<string> migrations = dbContext.Database.GetMigrations().ToList();

        if ( migrations.Count == 0 )
        {
            Console.WriteLine();
            Console.WriteLine( "No migrations found. Create one with: dotnet ef migrations add <Name>" );

            return;
        }

        HashSet<string> pending = ( await dbContext.Database.GetPendingMigrationsAsync() )
            .ToHashSet( StringComparer.Ordinal );

        Console.WriteLine();
        Console.WriteLine( "Migrations:" );

        foreach ( string migration in migrations )
        {
            Console.WriteLine(
                pending.Contains( migration ) ? $"  [new] {migration}" : $"        {migration}" );
        }

        if ( pending.Count == 0 )
        {
            Console.WriteLine();
            Console.WriteLine( "Database is up to date." );

            return;
        }

        Console.WriteLine();
        Console.WriteLine( $"Applying {pending.Count} pending migration(s)..." );

        await dbContext.Database.MigrateAsync();

        Console.WriteLine( $"Done. Applied: {pending.Count}. Total: {migrations.Count}." );
    }
}
