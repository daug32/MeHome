using MeHome.Application.Telegram;
using MeHome.Entities;

namespace MeHome.DataAccess.SQLite.Repositories;

public class TelegramUserRepository : Repository<TelegramUser>, ITelegramUserRepository
{
    public TelegramUserRepository( MeHomeDbContext context )
        : base( context ) {}
}
