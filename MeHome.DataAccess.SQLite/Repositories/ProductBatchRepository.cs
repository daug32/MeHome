using MeHome.Application.Products;
using MeHome.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite.Repositories;

public class ProductBatchRepository : Repository<ProductBatch>, IProductBatchRepository
{
    public ProductBatchRepository( MeHomeDbContext context ) : base( context ) {}

    public Task<decimal> CountAvailableProductsAsync( long productId, CancellationToken token )
    {
        return DbSet
            .Where( x => x.ProductId == productId && x.Count > 0 )
            .SumAsync( x => x.Count, token );
    }

    public Task<ProductBatch?> GetNearestByTimeBatchAsync( long productId, CancellationToken token )
    {
        DateTime minDate = DateTime.UtcNow.Date;
        return DbSet
            .Where( x => x.Count > 0 && x.ProductId == productId )
            .Where( x => x.AdditionDateTimeUtc >= minDate )
            .OrderBy( x => x.Id )
            .FirstOrDefaultAsync( token );
    }
}
