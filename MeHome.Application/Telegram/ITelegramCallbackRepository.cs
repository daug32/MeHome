using MeHome.Application.DataAccess.Repositories;
using MeHome.Entities.Telegram;

namespace MeHome.Application.Telegram;

public interface ITelegramCallbackRepository : IRepository<TelegramCallback>
{
}
