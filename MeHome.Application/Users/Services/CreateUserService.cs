using MeHome.Application.DataAccess;
using MeHome.Application.Telegram;
using MeHome.Application.Users.Repositories;
using MeHome.Entities;

namespace MeHome.Application.Users.Services;

public class CreateUserService : ICreateUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITelegramUserRepository _telegramUserRepository;

    public CreateUserService( IUserRepository userRepository, IUnitOfWork unitOfWork, ITelegramUserRepository telegramUserRepository )
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _telegramUserRepository = telegramUserRepository;
    }

    public async Task<CommonApplicationResult<UserModel>> CreateUserAsync( string username, CancellationToken token )
    {
        if ( await _userRepository.AnyAsync( x => x.Username == username, token ) )
        {
            return CommonApplicationResult<UserModel>.Failure( "Username is already taken" );
        }

        var user = new User( username );
        await _userRepository.AddAsync( user, token );
        await _unitOfWork.SaveChangesAsync( token );

        var tgUser = new TelegramUser( user.Id );
        await _telegramUserRepository.AddAsync( tgUser, token );

        try
        {
            await _unitOfWork.SaveChangesAsync( token );
        }
        catch
        {
            _userRepository.Remove( user );
            await _unitOfWork.SaveChangesAsync( token );
        }
        
        return CommonApplicationResult<UserModel>.Success( new UserModel()
        {
            TelegramUser = tgUser,
            User = user
        } );
    }
}