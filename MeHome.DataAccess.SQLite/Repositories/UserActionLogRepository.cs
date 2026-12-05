using MeHome.Application.Users.Repositories;
using MeHome.Entities;

namespace MeHome.DataAccess.SQLite.Repositories;

public class UserActionLogRepository : Repository<UserActionLog>, IUserActionLogRepository
{
    public UserActionLogRepository( MeHomeDbContext context ) : base( context ) {}
}
