namespace MeHome.Application.Telegram;

/// <summary>Выбирает получателей и фиксирует попытку отправки по московскому времени.</summary>
public interface IBotSettingsRepository
{
    /// <summary>Возвращает привязанные чаты с напоминанием на заданную минуту.</summary>
    Task<List<long>> GetDueReminderChatIdsAsync( TimeOnly time, DateOnly date, CancellationToken token );

    /// <summary>Резервирует сегодняшнюю отправку при совпадении текущих настроек.</summary>
    Task<bool> TryClaimReminderAsync( long chatId, TimeOnly time, DateOnly date, CancellationToken token );
}
