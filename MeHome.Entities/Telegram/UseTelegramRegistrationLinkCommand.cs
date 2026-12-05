namespace MeHome.Entities;

public class UseTelegramRegistrationLinkCommand
{
    public long TelegramId { get; set; }

    public UseTelegramRegistrationLinkCommand( long telegramId )
    {
        TelegramId = telegramId;
    }
}
