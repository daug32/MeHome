using Common.Configuration.Helpers;

namespace Common.Configuration.Configurations;

public class TelegramConfiguration : IConfigurationModel
{
    public string SectionName => "Telegram";

    public string BotToken { get; set; }
    public string BotUsername { get; set; }
    public int PollingTimeoutSeconds { get; set; } = 30;
    public bool DropPendingUpdates { get; set; }
}
