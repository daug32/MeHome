using MeHome.Application.DataAccess;
using MeHome.Application.Users.Repositories;
using MeHome.Entities;

namespace MeHome.Console.UseCases.Users;

public class DeleteUserCommandHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler( IUserRepository userRepository, IUnitOfWork unitOfWork )
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( CancellationToken token )
    {
        System.Console.Write( "UserId: " );
        string? strUserId = System.Console.ReadLine()?.Trim();
        if ( String.IsNullOrWhiteSpace( strUserId ) || !Int64.TryParse( strUserId, out long userId ) )
        {
            System.Console.WriteLine( "Invalid userId" );
            return;
        }

        User? user = await _userRepository.FirstOrDefaultAsync( x => x.Id == userId, token );
        if ( user == null )
        {
            System.Console.WriteLine( "User was not found" );
            return;
        }

        _userRepository.Remove( user );
        await _unitOfWork.SaveChangesAsync( token );
    }
}
