using MeHome.Application;
using MeHome.Application.Users;
using MeHome.Application.Users.Services;

namespace MeHome.Console.UseCases.Users;

public class CreateUserCommandHandler
{
    private readonly ICreateUserService _createUserService;

    public CreateUserCommandHandler( ICreateUserService createUserService )
    {
        _createUserService = createUserService;
    }

    public async Task HandleAsync( CancellationToken token )
    {
        System.Console.Write( "Username: " );
        string? username = System.Console.ReadLine()?.Trim();
        if ( String.IsNullOrWhiteSpace( username ) )
        {
            System.Console.WriteLine( "Username was not provided" );
            return;
        }

        CommonApplicationResult<UserModel> result = await _createUserService.CreateUserAsync( username, token );
        if ( !result.IsSuccess )
        {
            System.Console.WriteLine( $"Failed to create user. Error: {result.ErrorMessage}" );
            return;
        }

        System.Console.WriteLine( "User created" );
        System.Console.WriteLine( $"UserId: {result.Data!.User.Id}" );
    }
}
