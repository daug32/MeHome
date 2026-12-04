namespace MeHome.Entities.Products;

public class ProductBatch
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public DateTime AdditionDateTimeUtc { get; set; }
    public decimal Count { get; set; }
    
    // Private ctor for EF
    private ProductBatch() {}

    public ProductBatch( long productId, decimal count )
    {
        ProductId = productId;
        AdditionDateTimeUtc = DateTime.UtcNow;
        Count = count < 0 ? throw new ArgumentException( "Count must be greater than 0" ) : count;
    }

    public void Update( SetProductBatchCountCommand command )
    {
        Count = command.NewCount;
    }
}