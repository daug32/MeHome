namespace Scheduler.Interfaces;

/// <summary>Задание, которое планировщик запускает по расписанию.</summary>
public interface IRecurringTask
{
    /// <summary>Выполняет один запланированный запуск.</summary>
    Task Execute( CancellationToken token );
}
