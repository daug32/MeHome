using System.Text;

namespace MeHome.Entities.Products;

public class Product
{
    public long Id { get; set; }
    public string Name { get; private set; }
    public int ExpirationDays { get; private set; } = 0;
    public decimal RequiredCount { get; private set; } = 0;
    public decimal DefaultCountDecrement { get; private set; }
    public ProductGroupType GroupType { get; private set; }
    public ProductUnit Unit { get; private set; }

    public Product( string name, decimal defaultCountDecrement, ProductUnit unit = ProductUnit.Piece )
    {
        Name = SerializeName( name ) ?? throw new ArgumentException( "Name was not provided" );
        Unit = unit;
        DefaultCountDecrement = defaultCountDecrement;
        GroupType = ProductGroupType.Other;
    }

    public static string? SerializeName( string? name )
    {
        return String.IsNullOrWhiteSpace( name ) ? null : name.Trim().ToLower();
    }

    public string GetPrettyName()
    {
        return GetPrettyName( Name )!;
    }

    public static string? GetPrettyName( string? name )
    {
        if ( String.IsNullOrWhiteSpace( name ) )
        {
            return null;
        }

        if ( name.Length < 2 )
        {
            return name;
        }

        var strBuilder = new StringBuilder();
        int quotesCount = 0;
        for ( int i = 0; i < name.Length; i++ )
        {
            if ( i == 0 )
            {
                strBuilder.Append( Char.ToUpper( name[ i ] ) );
                continue;
            }

            if ( i - 1 >= 0 && name[ i - 1 ] == '"' )
            {
                quotesCount++;

                if ( quotesCount % 10 == 1 )
                {
                    strBuilder.Append( Char.ToUpper( name[ i ] ) );
                    continue;
                }
            }

            strBuilder.Append( name[ i ] );
        }

        return strBuilder.ToString();
    }

    /// <summary>Заменяет остатки при смене единицы и возвращает новую партию.</summary>
    public ProductBatch ChangeUnit( ProductUnit unit, decimal actualCount, decimal requiredCount, IReadOnlyCollection<ProductBatch> batches )
    {
        if ( !Enum.IsDefined( unit ) || unit == Unit )
        {
            throw new ArgumentException( "Expected a different product unit.", nameof( unit ) );
        }
        ArgumentOutOfRangeException.ThrowIfNegative( actualCount );
        ArgumentOutOfRangeException.ThrowIfNegative( requiredCount );
        if ( batches.Any( batch => batch.ProductId != Id ) )
        {
            throw new ArgumentException( "Batch belongs to another product.", nameof( batches ) );
        }

        foreach ( ProductBatch batch in batches )
        {
            batch.Count = 0;
        }
        Unit = unit;
        RequiredCount = requiredCount;
        return new ProductBatch( Id, actualCount );
    }

    public void Update( UpdateProductCommand command )
    {
        Name = command.ProductName;
        ExpirationDays = command.ExpirationDays;
        RequiredCount = command.RequiredCount;
        GroupType = command.GroupType;
    }
}
