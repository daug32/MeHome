using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite;

public class MeHomeDbContext : DbContext
{
    public MeHomeDbContext( DbContextOptions<MeHomeDbContext> options )
        : base( options ) {}

    protected override void OnModelCreating( ModelBuilder modelBuilder )
    {
        modelBuilder.ApplyConfigurationsFromAssembly( typeof( MeHomeDbContext ).Assembly );
    }
}
