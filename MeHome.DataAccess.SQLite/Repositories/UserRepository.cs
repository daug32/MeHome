using MeHome.Application.Users.Repositories;
using MeHome.Entities;

namespace MeHome.DataAccess.SQLite.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository( MeHomeDbContext context )
        : base( context ) {}
}
