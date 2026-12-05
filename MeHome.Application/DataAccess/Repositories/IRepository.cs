using System.Linq.Expressions;

namespace MeHome.Application.DataAccess.Repositories;

public interface IRepository<TEntity>
    where TEntity : class
{
    Task AddAsync( TEntity entity, CancellationToken cancellationToken );

    Task AddAsync( IEnumerable<TEntity> entities, CancellationToken cancellationToken );

    void Remove( TEntity entity );

    void Remove( IEnumerable<TEntity> entities );

    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<TEntity> FirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<TEntity?> SingleOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<TEntity> SingleAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<List<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken );

    Task<bool> AnyAsync( CancellationToken cancellationToken );

    Task<List<TEntity>> GetAllAsync( CancellationToken cancellationToken );

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate,
        CancellationToken cancellationToken );

    void Update( TEntity entity );

    void Update( IEnumerable<TEntity> entities );
}
