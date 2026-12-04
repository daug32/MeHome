namespace Scheduler.Interfaces;

/// <summary>Данные фонового задания, передаваемые его обработчику.</summary>
public interface ITask
{
    string Queue { get; }

    /// <summary>Возвращает стабильное имя, по которому можно отменить отложенные задания.</summary>
    string DisplayName();
}
