namespace MeHome.Application.Users.Services;

public interface ICreateUserService
{
    Task<CommonApplicationResult<UserModel>> CreateUserAsync( string username, CancellationToken token );
}
