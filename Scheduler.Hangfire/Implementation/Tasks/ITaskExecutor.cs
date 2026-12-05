using System.ComponentModel;
using Hangfire;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation.Tasks;

/// <summary>Точка входа Hangfire для разового задания.</summary>
public interface ITaskExecutor
{
    /// <summary>Передаёт задание обработчику с общей политикой повторных попыток.</summary>
    [DisplayName( "{0}" )]
    Task Execute<TTask>( TTask task, CancellationToken token ) where TTask : ITask;

    /// <summary>Передаёт задание обработчику с отключёнными автоматическими повторами.</summary>
    [DisplayName( "{0}" )]
    [AutomaticRetry( Attempts = 0 )]
    Task ExecuteWithoutRetries<TTask>( TTask task, CancellationToken token ) where TTask : ITask;
}
