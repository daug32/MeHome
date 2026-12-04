using Hangfire;
using Hangfire.States;
using Hangfire.Storage.Monitoring;
using Scheduler.Hangfire.Implementation.Tasks;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation;

internal sealed class TaskRemover( JobStorage storage, IBackgroundJobClient jobClient ) : ITaskRemover
{
    public void Remove<TTask>( TTask task ) where TTask : ITask
    {
        string displayName = task.DisplayName();
        foreach ( (string id, ScheduledJobDto scheduled) in storage.GetMonitoringApi().ScheduledJobs( 0, Int32.MaxValue ) )
        {
            if ( scheduled.Job?.Type == typeof( ITaskExecutor )
                 && scheduled.Job.Args[0] is ITask candidate
                 && candidate.DisplayName() == displayName )
            {
                jobClient.Delete( id, ScheduledState.StateName );
            }
        }
    }
}
