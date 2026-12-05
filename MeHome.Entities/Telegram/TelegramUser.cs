namespace MeHome.Entities;

public class TelegramUser
{
    public long Id { get; private set; }

    public BotSettings Settings { get; private set; } = null!;
    public long UserId { get; set; }
    public long? TelegramId { get; set; }
    public TelegramUserState State { get; set; }

    public string? RegistrationKey { get; set; }
    public DateTime? RegistrationKeyExpirationDateTimeUtc { get; set; }
    
    // Private ctor for EF
    private TelegramUser() {}

    public TelegramUser( long userId )
    {
        Settings = new BotSettings();
        UserId = userId;
        State = TelegramUserState.Free;
    }

    public string? BuildTelegramLink( string botUsername )
    {
        if ( String.IsNullOrWhiteSpace( botUsername ) )
        {
            return null;
        }

        if ( !HasActiveRegistrationLink() )
        {
            return null;
        }
        
        return $"https://t.me/{botUsername}?start={RegistrationKey}";
    }

    public bool HasActiveRegistrationLink()
    {
        return 
            !String.IsNullOrWhiteSpace( RegistrationKey ) &&
            DateTime.UtcNow < RegistrationKeyExpirationDateTimeUtc.Value;
    }

    public void Update( UseTelegramRegistrationLinkCommand command )
    {
        TelegramId = command.TelegramId;
        State = TelegramUserState.Free;
        RegistrationKey = null;
        RegistrationKeyExpirationDateTimeUtc = null;
    }

    public void Update( CreateTelegramRegistrationLinkCommand _ )
    {
        RegistrationKey = Guid.NewGuid().ToString();
        RegistrationKeyExpirationDateTimeUtc = DateTime.UtcNow.AddHours( 3 );
    }
}
