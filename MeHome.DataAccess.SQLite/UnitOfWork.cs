using MeHome.Application.DataAccess;

namespace MeHome.DataAccess.SQLite;

public class UnitOfWork : IUnitOfWork
{
    private readonly MeHomeDbContext _context;

    public UnitOfWork( MeHomeDbContext context )
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync( CancellationToken cancellationToken )
    {
        return _context.SaveChangesAsync( cancellationToken );
    }
}
