using System.Text.Json;

namespace MeHome.Entities.Telegram;

public class TelegramCallback
{
    public const int IdLength = 39; // "cb_" + guid
    public const int HandlerTypeNameMaxLength = 250;
    
    public string Id { get; private set; }
    public string HandlerTypeName { get; private init; }
    public string? AdditionalData { get; private init; }

    // Private ctor for EF
    private TelegramCallback() {}

    public static TelegramCallback Create<TButtonHandler>() where TButtonHandler : class
    {
        return new TelegramCallback()
        {
            Id = CreateId(),
            HandlerTypeName = typeof( TButtonHandler ).FullName,
            AdditionalData = null,
        };
    }

    public static TelegramCallback Create<TButtonHandler, TData>( TData data ) where TButtonHandler : class
    {
        return new TelegramCallback()
        {
            Id = CreateId(),
            HandlerTypeName = typeof( TButtonHandler ).FullName, 
            AdditionalData = JsonSerializer.Serialize( data ),
        };
    }

    public static bool IsCallback( string? callback )
    {
        return
            !String.IsNullOrWhiteSpace( callback ) && 
            callback.StartsWith( "cb_" ) &&
            callback.Length == IdLength;
    }

    public bool TryDeserialize<TData>( out TData? result )
    {
        if ( String.IsNullOrWhiteSpace( AdditionalData ) )
        {
            result = default;
            return false;
        }

        try
        {
            result = JsonSerializer.Deserialize<TData>( AdditionalData );
            return result is not null;
        }
        catch
        {
            result = default;
            return false;
        }
    }

    private static string CreateId()
    {
        return $"cb_{Guid.NewGuid()}";
    }
}