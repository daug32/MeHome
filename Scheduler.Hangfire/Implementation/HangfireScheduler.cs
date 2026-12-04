using Hangfire;
using Scheduler.Hangfire.Implementation.RecurringTasks;
using Scheduler.Hangfire.Implementation.Tasks;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation;

internal sealed class HangfireScheduler(
    IBackgroundJobClient jobClient,
    IRecurringJobManager recurringJobManager ) : ITaskScheduler
{
    public string Enqueue<TTask>( TTask task, bool disableRetry = false ) where TTask : ITask
    {
        if ( disableRetry )
        {
            return jobClient.Enqueue<ITaskExecutor>( task.Queue, e => e.ExecuteWithoutRetries( task, CancellationToken.None ) );
        }

        return jobClient.Enqueue<ITaskExecutor>( task.Queue, e => e.Execute( task, CancellationToken.None ) );
    }

    public string Schedule<TTask>( TTask task, TimeSpan delay ) where TTask : ITask
    {
        return jobClient.Schedule<ITaskExecutor>( task.Queue, e => e.Execute( task, CancellationToken.None ), delay );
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
        recurringJobManager.AddOrUpdate<IRecurringTaskExecutor>(
            taskType.Name,
            queue,
            executor => executor.Execute( taskType, CancellationToken.None ),
            cron,
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc } );
        return taskType.Name;
    }
}
