using MeHome.Entities;

namespace MeHome.Application.Users;

public class UserModel
{
    public User User { get; set; }
    public TelegramUser TelegramUser { get; set; }
}
