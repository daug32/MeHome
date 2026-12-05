namespace Scheduler.Interfaces;

/// <summary>Обработчик фонового задания заданного типа.</summary>
public interface ITaskHandler<in TTask> where TTask : ITask
{
    /// <summary>Выполняет задание с переданными параметрами.</summary>
    Task Handle( TTask task, CancellationToken token );
}
