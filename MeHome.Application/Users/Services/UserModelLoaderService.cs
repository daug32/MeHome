using MeHome.Application.Telegram;
using MeHome.Application.Users.Repositories;
using MeHome.Entities;

namespace MeHome.Application.Users.Services;

public class UserModelLoaderService : IUserModelLoaderService
{
    private readonly IUserRepository _userRepository;
    private readonly ITelegramUserRepository _telegramUserRepository;

    public UserModelLoaderService( IUserRepository userRepository, ITelegramUserRepository telegramUserRepository )
    {
        _userRepository = userRepository;
        _telegramUserRepository = telegramUserRepository;
    }

    public async Task<List<UserModel>> LoadAsync( CancellationToken token )
    {
        List<User> users = await _userRepository.GetAllAsync( token );
        List<TelegramUser> tgUsers = await _telegramUserRepository.GetAllAsync( token );

        var result = new List<UserModel>();
        foreach ( User user in users )
        {
            result.Add( new UserModel()
            {
                User = user,
                TelegramUser = tgUsers.Single( x => x.UserId == user.Id )
            } );
        }

        return result;
    }

    public async Task<UserModel?> LoadAsync( long userId, CancellationToken token )
    {
        User? user = await _userRepository.SingleOrDefaultAsync( x => x.Id == userId, token );
        if ( user == null )
        {
            return null;
        }

        return new UserModel
        {
            User = user,
            TelegramUser = await _telegramUserRepository.SingleAsync( x => x.UserId == userId, token )
        };
    }
}
