namespace Scheduler.Interfaces;

/// <summary>Планирование разовых и периодических фоновых заданий.</summary>
public interface ITaskScheduler
{
    /// <summary>Ставит задание в очередь и возвращает его идентификатор.</summary>
    string Enqueue<TTask>( TTask task, bool disableRetry = false ) where TTask : ITask;

    /// <summary>Планирует задание с задержкой и возвращает его идентификатор.</summary>
    string Schedule<TTask>( TTask task, TimeSpan delay ) where TTask : ITask;

    /// <summary>Планирует несколько заданий с одинаковой задержкой.</summary>
    void ScheduleRange<TTask>( IEnumerable<TTask> tasks, TimeSpan delay ) where TTask : ITask;

    /// <summary>Создаёт или обновляет расписание в UTC и возвращает его идентификатор.</summary>
    string AddRecurringTask<TRecurringTask>( string queue, string cron ) where TRecurringTask : IRecurringTask;
}
