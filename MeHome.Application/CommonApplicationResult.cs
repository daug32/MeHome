namespace MeHome.Application;

public class CommonApplicationResult<TData> where TData : class
{
    public bool IsSuccess => String.IsNullOrWhiteSpace( ErrorMessage );
    public string? ErrorMessage { get; set; }
    public TData? Data { get; set; }

    public static CommonApplicationResult<TData> Failure( string errorMessage )
    {
        return new CommonApplicationResult<TData>()
        {
            Data = null,
            ErrorMessage = errorMessage
        };
    }

    public static CommonApplicationResult<TData> Success( TData data )
    {
        return new CommonApplicationResult<TData>()
        {
            Data = data,
            ErrorMessage = null
        };
    }
}

public class CommonApplicationResult
{
    public bool IsSuccess => String.IsNullOrWhiteSpace( ErrorMessage );
    public string? ErrorMessage { get; set; }

    public static CommonApplicationResult Failure( string errorMessage )
    {
        return new CommonApplicationResult
        {
            ErrorMessage = errorMessage
        };
    }

    public static CommonApplicationResult Success()
    {
        return new CommonApplicationResult
        {
            ErrorMessage = null
        };
    }
}
