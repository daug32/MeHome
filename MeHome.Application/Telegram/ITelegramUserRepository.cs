using MeHome.Application.DataAccess.Repositories;
using MeHome.Entities;

namespace MeHome.Application.Telegram;

public interface ITelegramUserRepository : IRepository<TelegramUser>
{
}
