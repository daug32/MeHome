using MeHome.Entities.Products;

namespace MeHome.Application.Tests;

public class ProductUnitTests
{
    [Theory]
    [InlineData( 750, 1000 )]
    [InlineData( 0, 0 )]
    public void ChangeUnit_ReplacesStockAndRequiredCount( int count, int required )
    {
        var product = new Product( "milk", 1 ) { Id = 4 };
        ProductBatch[] previous = [ new( product.Id, 1 ), new( product.Id, 2 ) ];

        ProductBatch batch = product.ChangeUnit( ProductUnit.Milliliter, count, required, previous );

        Assert.Equal( ProductUnit.Milliliter, product.Unit );
        Assert.Equal( required, product.RequiredCount );
        Assert.All( previous, item => Assert.Equal( 0, item.Count ) );
        Assert.Equal( product.Id, batch.ProductId );
        Assert.Equal( count, batch.Count );
    }

    [Fact]
    public void ChangeUnit_InvalidRequiredCountPreservesStock()
    {
        var product = new Product( "rice", 1 ) { Id = 7 };
        var batch = new ProductBatch( product.Id, 2.5m );

        Assert.Throws<ArgumentOutOfRangeException>( () => product.ChangeUnit( ProductUnit.Gram, 20, -1, [ batch ] ) );

        Assert.Equal( ProductUnit.Piece, product.Unit );
        Assert.Equal( 2.5m, batch.Count );
    }
}
