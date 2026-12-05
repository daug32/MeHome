namespace MeHome.Entities.Products;

public class UpdateProductCommand
{
    public string ProductName { get; }
    public int ExpirationDays { get; }
    public decimal RequiredCount { get; }
    public ProductGroupType GroupType { get; set; }

    public UpdateProductCommand(
        string productName,
        int expirationDays,
        decimal requiredCount,
        ProductGroupType groupType )
    {
        ProductName = Product.SerializeName( productName );
        ExpirationDays = expirationDays < 0 || expirationDays > 365 ? throw new ArgumentException( "ExpirationDays is unrealistic" ) : expirationDays;
        RequiredCount = requiredCount < 0 ? throw new ArgumentException( "RequiredCount must not be less than 0" ) : requiredCount;
        GroupType = groupType;
    }
}
