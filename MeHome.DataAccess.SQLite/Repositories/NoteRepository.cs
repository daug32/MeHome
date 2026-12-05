using MeHome.Application.Notes;
using MeHome.Entities.Notes;
using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite.Repositories;

internal sealed class NoteRepository : Repository<Note>, INoteRepository
{
    public NoteRepository( MeHomeDbContext context ) : base( context ) {}

    public Task<List<Note>> ListAsync( long userId, int offset, int count, CancellationToken token )
    {
        return DbSet.AsNoTracking().Where( n => n.UserId == userId )
            .OrderByDescending( n => n.CreationDateUtc ).ThenByDescending( n => n.Id )
            .Skip( offset ).Take( count ).ToListAsync( token );
    }

    public Task<Note?> FindAsync( long userId, long noteId, CancellationToken token )
    {
        return DbSet.SingleOrDefaultAsync( n => n.UserId == userId && n.Id == noteId, token );
    }
}
