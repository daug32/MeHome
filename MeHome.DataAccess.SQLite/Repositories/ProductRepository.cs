using MeHome.Application.Products;
using MeHome.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository( MeHomeDbContext context ) : base( context ) {}

    public Task<List<int>> GetMostPopularExpirationDaysAsync( CancellationToken token )
    {
        return DbSet
            .GroupBy( x => x.ExpirationDays )
            .OrderByDescending( x => x.Count() )
            .Select( x => x.Key )
            .Take( 3 )
            .ToListAsync( cancellationToken: token );
    }

    public Task<List<decimal>> GetMostPopularRequiredCountAsync( ProductUnit unit, CancellationToken token )
    {
        return DbSet
            .Where( x => x.Unit == unit )
            .GroupBy( x => x.RequiredCount )
            .OrderByDescending( x => x.Count() )
            .Select( x => x.Key )
            .Take( 3 )
            .ToListAsync( token );
    }
}
