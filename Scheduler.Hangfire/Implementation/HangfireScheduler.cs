using Hangfire;
using Scheduler.Hangfire.Implementation.RecurringTasks;
using Scheduler.Hangfire.Implementation.Tasks;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation;

internal sealed class HangfireScheduler : ITaskScheduler
{
    private readonly IBackgroundJobClient _jobClient;
    private readonly IRecurringJobManager _recurringJobManager;

    public HangfireScheduler( IBackgroundJobClient jobClient, IRecurringJobManager recurringJobManager )
    {
        _jobClient = jobClient;
        _recurringJobManager = recurringJobManager;
    }

    public string Enqueue<TTask>( TTask task, bool disableRetry = false ) where TTask : ITask
    {
        if ( disableRetry )
        {
            return _jobClient.Enqueue<ITaskExecutor>( task.Queue, e => e.ExecuteWithoutRetries( task, CancellationToken.None ) );
        }

        return _jobClient.Enqueue<ITaskExecutor>( task.Queue, e => e.Execute( task, CancellationToken.None ) );
    }

    public string Schedule<TTask>( TTask task, TimeSpan delay ) where TTask : ITask
    {
        return _jobClient.Schedule<ITaskExecutor>( task.Queue, e => e.Execute( task, CancellationToken.None ), delay );
    }

    public void ScheduleRange<TTask>( IEnumerable<TTask> tasks, TimeSpan delay ) where TTask : ITask
    {
        foreach ( TTask task in tasks )
        {
            Schedule( task, delay );
        }
    }

    public string AddRecurringTask<TRecurringTask>( string queue, string cron ) where TRecurringTask : IRecurringTask
    {
        Type taskType = typeof( TRecurringTask );
        _recurringJobManager.AddOrUpdate<IRecurringTaskExecutor>(
            taskType.Name,
            queue,
            executor => executor.Execute( taskType, CancellationToken.None ),
            cron,
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc } );
        return taskType.Name;
    }
}
