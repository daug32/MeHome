using MeHome.Application.Users;
using MeHome.Application.Users.Services;

namespace MeHome.Console.UseCases.Users;

public class ListUsersQueryHandler
{
    private readonly IUserModelLoaderService _userModelLoaderService;

    public ListUsersQueryHandler( IUserModelLoaderService userModelLoaderService )
    {
        _userModelLoaderService = userModelLoaderService;
    }

    public async Task HandleAsync( CancellationToken token )
    {
        List<UserModel> users = await _userModelLoaderService.LoadAsync( token );
        if ( !users.Any() )
        {
            System.Console.WriteLine( "No users found" );
            return;
        }

        foreach ( UserModel user in users )
        {
            System.Console.WriteLine( $"UserId: {user.User.Id} ({user.User.Username})" );
            System.Console.WriteLine( $"HasActiveRegistrationLink: {user.TelegramUser.HasActiveRegistrationLink()}" );
            System.Console.WriteLine();
        }
    }
}
