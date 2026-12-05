using Common.Configuration.Helpers;
using MeHome.DataAccess.SQLite;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MeHome.Migrations;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MeHomeDbContext>
{
    public MeHomeDbContext CreateDbContext( string[] args )
    {
        IConfiguration configuration = MigrationConfiguration.Build();

        return new MeHomeDbContext(
            DbContextOptionsFactory.Create( configuration.GetDatabaseConnectionString() ) );
    }
}
