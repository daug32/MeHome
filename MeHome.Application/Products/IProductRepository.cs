using MeHome.Application.DataAccess.Repositories;
using MeHome.Entities.Products;

namespace MeHome.Application.Products;

public interface IProductRepository : IRepository<Product>
{
    Task<List<int>> GetMostPopularExpirationDaysAsync( CancellationToken token );

    Task<List<decimal>> GetMostPopularRequiredCountAsync( ProductUnit unit, CancellationToken token );
}
