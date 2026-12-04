using MeHome.Application.Drafts;
using MeHome.Entities.Drafts;

namespace MeHome.DataAccess.SQLite.Repositories;

public class DraftRepository : Repository<Draft>, IDraftRepository
{
    public DraftRepository( MeHomeDbContext context ) : base( context ) {}

    public Task<Draft?> FirstOrDefaultActiveAsync( long userId, DraftType type, CancellationToken token )
    {
        return FirstOrDefaultAsync( x => x.UserId == userId && x.Type == type && !x.IsCompleted, token );
    }

    public Task<List<Draft>> FindAllActiveAsync( long userId, IReadOnlyCollection<DraftType> types, CancellationToken token )
    {
        return FindAsync( x => x.UserId == userId && types.Contains( x.Type ) && !x.IsCompleted, token );
    }
}
