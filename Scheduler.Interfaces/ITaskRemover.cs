namespace Scheduler.Interfaces;

/// <summary>Отмена отложенных заданий.</summary>
public interface ITaskRemover
{
    /// <summary>Отменяет ожидающие запуска задания с тем же именем <see cref="ITask.DisplayName"/>.</summary>
    void Remove<TTask>( TTask task ) where TTask : ITask;
}
