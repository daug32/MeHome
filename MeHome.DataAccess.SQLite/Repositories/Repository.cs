using System.Linq.Expressions;
using MeHome.Application.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite.Repositories;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    protected readonly DbSet<TEntity> DbSet;

    public Repository( MeHomeDbContext context )
    {
        DbSet = context.Set<TEntity>();
    }

    public Task AddAsync( TEntity entity, CancellationToken cancellationToken )
    {
        return DbSet.AddAsync( entity, cancellationToken ).AsTask();
    }

    public Task AddAsync( IEnumerable<TEntity> entities, CancellationToken cancellationToken )
    {
        return DbSet.AddRangeAsync( entities, cancellationToken );
    }

    public void Remove( TEntity entity )
    {
        DbSet.Remove( entity );
    }

    public void Remove( IEnumerable<TEntity> entities )
    {
        DbSet.RemoveRange( entities );
    }

    public Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.FirstOrDefaultAsync( predicate, cancellationToken );
    }

    public Task<TEntity> FirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.FirstAsync( predicate, cancellationToken );
    }

    public Task<TEntity?> SingleOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.SingleOrDefaultAsync( predicate, cancellationToken );
    }

    public Task<TEntity> SingleAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.SingleAsync( predicate, cancellationToken );
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.AnyAsync( predicate, cancellationToken );
    }

    public Task<List<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken )
    {
        return DbSet.Where( predicate ).ToListAsync( cancellationToken );
    }

    public Task<bool> AnyAsync( CancellationToken cancellationToken )
    {
        return DbSet.AnyAsync( cancellationToken );
    }

    public Task<List<TEntity>> GetAllAsync( CancellationToken cancellationToken )
    {
        return DbSet.ToListAsync( cancellationToken );
    }

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate,
        CancellationToken cancellationToken )
    {
        return predicate == null
            ? DbSet.CountAsync( cancellationToken )
            : DbSet.CountAsync( predicate, cancellationToken );
    }

    public void Update( TEntity entity )
    {
        DbSet.Update( entity );
    }

    public void Update( IEnumerable<TEntity> entities )
    {
        DbSet.UpdateRange( entities );
    }
}
