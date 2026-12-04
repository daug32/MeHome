namespace MeHome.Application.DataAccess;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync( CancellationToken cancellationToken );
}
