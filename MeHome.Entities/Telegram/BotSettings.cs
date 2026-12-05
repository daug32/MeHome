namespace MeHome.Entities;

/// <summary>Персональные настройки напоминаний о покупках.</summary>
public sealed class BotSettings
{
    public long TelegramUserId { get; private set; }
    public TimeOnly? ReminderTimeMsk { get; set; }
    public DateOnly? LastAttemptDateMsk { get; private set; }
}
