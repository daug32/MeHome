using System.Text;
using System.Text.RegularExpressions;
using Iveonik.Stemmers;
using MeHome.Entities.Products;

namespace MeHome.Application.Products;

public static partial class ProductSearch
{
    private const string EnglishKeys = "qwertyuiop[]asdfghjkl;'zxcvbnm,.`";
    private const string RussianKeys = "йцукенгшщзхъфывапролджэячсмитьбюё";
    private const string Alphabet = "абвгдежзийклмнопрстуфхцчшщъыьэюя";
    private static readonly string[] _latin =
        "a b v g d e zh z i y k l m n o p r s t u f kh ts ch sh shch _ y _ e yu ya".Split( ' ' );

    private static readonly Regex _words = new Regex( @"\p{L}+|\p{Nd}+(?:[.,]\p{Nd}+)*" );

    /// <summary>Возвращает продукты по степени совпадения с названием и отображаемым названием группы.</summary>
    public static List<Product> Find( string? query, IEnumerable<Product> products, Func<ProductGroupType, string> groupName )
    {
        var stemmer = new RussianStemmer();
        string normalized = Normalize( query ?? "" );
        string[] words = Tokens( normalized );
        if ( words.Length == 0 )
        {
            return [];
        }

        string[] switched = Tokens( SwitchLayout( normalized ) );
        bool tryLayout = switched.Length > 0 && !switched.SequenceEqual( words )
            && words.Where( IsNumber ).SequenceEqual( switched.Where( IsNumber ) );
        return products.Select( product =>
            {
                string[] name = Tokens( Normalize( product.Name ) );
                string[] group = Tokens( Normalize( groupName( product.GroupType ) ) );
                var score = Score( words, name, group, stemmer );
                if ( tryLayout )
                {
                    var alternate = Score( switched, name, group, stemmer );
                    alternate.ExactName = false;
                    alternate.Quality -= 1;
                    if ( alternate.CompareTo( score ) > 0 )
                    {
                        score = alternate;
                    }
                }
                return (product, score);
            } )
            .Where( hit => hit.score.Matches > 0 )
            .OrderByDescending( hit => hit.score )
            .ThenBy( hit => hit.product.Name, StringComparer.OrdinalIgnoreCase )
            .ThenBy( hit => hit.product.Id )
            .Select( hit => hit.product )
            .ToList();
    }

    private static (bool ExactName, int Matches, int Quality, int NameMatches) Score(
        string[] query, string[] name, string[] group, RussianStemmer stemmer )
    {
        int matches = 0, quality = 0, nameMatches = 0;
        foreach ( string word in query.Distinct() )
        {
            int inName = name.Select( token => Similarity( word, token, stemmer ) ).DefaultIfEmpty().Max();
            int inGroup = group.Select( token => Similarity( word, token, stemmer ) ).DefaultIfEmpty().Max();
            int best = Math.Max( inName, inGroup );
            if ( best == 0 )
            {
                if ( IsNumber( word ) )
                {
                    return default;
                }
                continue;
            }
            matches++;
            quality += best;
            if ( best == inName )
            {
                nameMatches++;
            }
        }
        return (query.SequenceEqual( name ), matches, quality, nameMatches);
    }

    private static int Similarity( string word, string token, RussianStemmer stemmer )
    {
        if ( word == token )
        {
            return 10;
        }
        if ( IsNumber( word ) || IsNumber( token ) )
        {
            return 0;
        }
        if ( IsRussian( word ) != IsRussian( token ) && Transliterate( word ) == Transliterate( token ) )
        {
            return 9;
        }
        if ( word.Length <= 3 )
        {
            return 0;
        }
        if ( IsRussian( word ) && IsRussian( token ) && stemmer.Stem( word ) == stemmer.Stem( token ) )
        {
            return 8;
        }
        if ( token.StartsWith( word, StringComparison.Ordinal ) )
        {
            return 7;
        }
        int limit = word.Length >= 8 ? 2 : 1;
        if ( Math.Abs( word.Length - token.Length ) > limit )
        {
            return 0;
        }
        int distance = EditDistance( word, token );
        return distance <= limit ? 6 - distance : 0;
    }

    // Optimal string alignment distance, including one edit for adjacent transposed letters.
    private static int EditDistance( string left, string right )
    {
        int[] previous = Enumerable.Range( 0, right.Length + 1 ).ToArray();
        int[] older = new int[ previous.Length ];
        int[] current = new int[ previous.Length ];
        for ( int i = 1; i <= left.Length; i++ )
        {
            current[ 0 ] = i;
            for ( int j = 1; j <= right.Length; j++ )
            {
                int substitution = previous[ j - 1 ] + ( left[ i - 1 ] == right[ j - 1 ] ? 0 : 1 );
                current[ j ] = Math.Min( substitution, 1 + Math.Min( previous[ j ], current[ j - 1 ] ) );
                if ( i > 1 && j > 1 && left[ i - 1 ] == right[ j - 2 ] && left[ i - 2 ] == right[ j - 1 ] )
                {
                    current[ j ] = Math.Min( current[ j ], older[ j - 2 ] + 1 );
                }
            }
            (older, previous, current) = (previous, current, older);
        }
        return previous[ right.Length ];
    }

    private static string Normalize( string value )
    {
        return value.Normalize( NormalizationForm.FormKC ).ToLowerInvariant().Replace( 'ё', 'е' );
    }

    private static string[] Tokens( string value )
    {
        return _words.Matches( value ).Select( match => match.Value.Replace( ',', '.' ) ).ToArray();
    }

    private static bool IsRussian( string word )
    {
        return word.All( ch => ch is >= 'а' and <= 'я' );
    }

    private static bool IsNumber( string word )
    {
        return Char.IsDigit( word[ 0 ] );
    }

    private static string Transliterate( string word )
    {
        var result = new StringBuilder();
        foreach ( char ch in word )
        {
            int index = Alphabet.IndexOf( ch );
            if ( index < 0 )
            {
                result.Append( ch );
            }
            else if ( _latin[ index ] != "_" )
            {
                result.Append( _latin[ index ] );
            }
        }
        return result.ToString();
    }

    private static string SwitchLayout( string value )
    {
        bool toRussian = value.Any( ch => ch is >= 'a' and <= 'z' );
        string from = toRussian ? EnglishKeys : RussianKeys;
        string to = toRussian ? RussianKeys : EnglishKeys;
        var result = new StringBuilder( value.Length );
        for ( int i = 0; i < value.Length; i++ )
        {
            char ch = value[ i ];
            bool decimalSeparator = ch is '.' or ',' && i > 0 && i + 1 < value.Length
                && Char.IsDigit( value[ i - 1 ] ) && Char.IsDigit( value[ i + 1 ] );
            int index = from.IndexOf( ch );
            result.Append( index >= 0 && !decimalSeparator ? to[ index ] : ch );
        }
        return Normalize( result.ToString() );
    }
}
