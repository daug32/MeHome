using MeHome.Application.Drafts;
using MeHome.Entities.Drafts;

namespace MeHome.DataAccess.SQLite.Repositories;

public class DraftRepository : Repository<Draft>, IDraftRepository
{
    public DraftRepository( MeHomeDbContext context ) : base( context ) {}
}