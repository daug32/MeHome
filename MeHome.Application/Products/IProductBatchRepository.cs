using MeHome.Application.DataAccess.Repositories;
using MeHome.Entities.Products;

namespace MeHome.Application.Products;

public interface IProductBatchRepository : IRepository<ProductBatch>
{
    public Task<decimal> CountAvailableProductsAsync( long productId, CancellationToken token );
    Task<ProductBatch?> GetNearestByTimeBatchAsync( long productId, CancellationToken token );
}