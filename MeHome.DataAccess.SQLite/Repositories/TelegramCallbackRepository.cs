using MeHome.Application.Telegram;
using MeHome.Entities.Telegram;

namespace MeHome.DataAccess.SQLite.Repositories;

public class TelegramCallbackRepository : Repository<TelegramCallback>, ITelegramCallbackRepository
{
    public TelegramCallbackRepository( MeHomeDbContext context ) : base( context ) {}
}
