using System.ComponentModel;

namespace Scheduler.Hangfire.Implementation.RecurringTasks;

/// <summary>Точка входа Hangfire для периодического задания.</summary>
public interface IRecurringTaskExecutor
{
    /// <summary>Выполняет периодическое задание указанного типа.</summary>
    [DisplayName( "{0}" )]
    Task Execute( Type taskType, CancellationToken token );
}
