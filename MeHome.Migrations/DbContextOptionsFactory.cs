using MeHome.DataAccess.SQLite;
using Microsoft.EntityFrameworkCore;

namespace MeHome.Migrations;

public static class DbContextOptionsFactory
{
    public static DbContextOptions<MeHomeDbContext> Create( string connectionString )
    {
        return new DbContextOptionsBuilder<MeHomeDbContext>()
            .UseSqlite(
                connectionString,
                sqliteOptions => sqliteOptions.MigrationsAssembly(
                    typeof( DbContextOptionsFactory ).Assembly.GetName().Name ) )
            .Options;
    }
}
