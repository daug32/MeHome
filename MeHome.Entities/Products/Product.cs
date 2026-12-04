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

    public Product( string name, decimal defaultCountDecrement )
    {
        Name = SerializeName( name ) ?? throw new ArgumentException( "Name was not provided" );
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
        var quotesCount = 0;
        for ( int i = 0; i < name.Length; i++ )
        {
            if ( i == 0 )
            {
                strBuilder.Append( Char.ToUpper( name[i] ) );
                continue;
            }

            if ( i - 1 >= 0 && name[i - 1] == '"' )
            {
                quotesCount++;

                if ( quotesCount % 10 == 1 )
                {
                    strBuilder.Append( Char.ToUpper( name[i] ) );
                    continue;
                }
            }

            strBuilder.Append( name[i] );
        }

        return strBuilder.ToString();
    }

    public void Update( UpdateProductCommand command )
    {
        Name = command.ProductName;
        ExpirationDays = command.ExpirationDays;
        RequiredCount = command.RequiredCount;
        GroupType = command.GroupType;
    }
}