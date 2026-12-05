using Telegram.Bot.Types.Enums;

namespace MeHome.TelegramBot;

public class TelegramPollingOptions
{
    /// <summary>
    /// Update types the bot subscribes to. An empty collection means "all update types
    /// except chat member and reaction updates", which is the Bot API default.
    /// </summary>
    public IEnumerable<UpdateType> AllowedUpdates { get; set; } = Array.Empty<UpdateType>();

    /// <summary>Delay before retrying after a failed request to the Bot API.</summary>
    public TimeSpan ErrorDelay { get; set; } = TimeSpan.FromSeconds( 5 );

    /// <summary>Delay used for rate limiting errors that do not specify <c>retry_after</c>.</summary>
    public TimeSpan RateLimitFallbackDelay { get; set; } = TimeSpan.FromSeconds( 30 );
}
