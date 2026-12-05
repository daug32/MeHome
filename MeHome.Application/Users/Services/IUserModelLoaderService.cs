namespace MeHome.Application.Users.Services;

public interface IUserModelLoaderService
{
    Task<List<UserModel>> LoadAsync( CancellationToken token );
    Task<UserModel?> LoadAsync( long userId, CancellationToken token );
}
