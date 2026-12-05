using MeHome.Application.Products;
using MeHome.Entities.Products;

namespace MeHome.Application.Tests;

public class ProductSearchTests
{
    [Theory]
    [InlineData( "тварог" )]
    [InlineData( "тврог" )]
    [InlineData( "творрог" )]
    [InlineData( "твроог" )]
    [InlineData( "твор" )]
    [InlineData( "tvorog" )]
    [InlineData( "ndjhju" )]
    public void FindsApproximateName( string query )
    {
        Assert.Equal( [ "творог" ], Search( query, "сыр", "творог", "сок" ) );
    }

    [Theory]
    [InlineData( "молочных" )]
    [InlineData( "молочные" )]
    public void FindsGroupByDisplayedName( string query )
    {
        Assert.Equal( [ "сливки" ], Search( query, "сок", "сливки" ) );
    }

    [Theory]
    [InlineData( "молочные сливки" )]
    [InlineData( "сливки молочные" )]
    public void RanksCoverageAcrossNameAndGroupBeforePartialMatches( string query )
    {
        Assert.Equal( [ "сливки", "сливки растительные" ], Search( query, "сливки растительные", "сливки" ) );
    }

    [Fact]
    public void OrdersByExactNameThenNameTokenThenGroup()
    {
        Assert.Equal( [ "молочные", "конфеты молочные", "сливки" ],
            Search( "молочные", "сливки", "конфеты молочные", "молочные" ) );
    }

    [Theory]
    [InlineData( "КЕФИР 1,5%" )]
    [InlineData( "rtabh 1.5%" )]
    public void RequiresExactFatContent( string query )
    {
        Assert.Equal( [ "кефир 1.5%" ], Search( query, "кефир 1%", "кефир 1.5%" ) );
    }

    [Fact]
    public void RanksReorderedWordsAndAlternateSpellingAbovePartialMatch()
    {
        Assert.Equal( [ "чай зеленый", "чай чёрный" ], Search( "зелёный чай", "чай чёрный", "чай зеленый" ) );
    }

    [Theory]
    [InlineData( "сыр" )]
    [InlineData( "апельсин" )]
    [InlineData( "" )]
    [InlineData( "!!!" )]
    public void OmitsUnrelatedProducts( string query )
    {
        Assert.Empty( Search( query, "сок", "сор", "рис" ) );
    }

    private static string[] Search( string query, params string[] names )
    {
        var products = names.Select( name =>
        {
            var product = new Product( name, 1 );
            if ( name == "сливки" )
            {
                product.Update( new UpdateProductCommand( name, 1, 1, ProductGroupType.MilkBased ) );
            }
            return product;
        } );
        return ProductSearch.Find( query, products,
            group => group == ProductGroupType.MilkBased ? "Молочные продукты" : "Другое" )
            .Select( product => product.Name ).ToArray();
    }
}
