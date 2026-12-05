using Hangfire;
using Hangfire.States;
using Hangfire.Storage.Monitoring;
using Scheduler.Hangfire.Implementation.Tasks;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation;

internal sealed class TaskRemover : ITaskRemover
{
    private readonly JobStorage _storage;
    private readonly IBackgroundJobClient _jobClient;

    public TaskRemover( JobStorage storage, IBackgroundJobClient jobClient )
    {
        _storage = storage;
        _jobClient = jobClient;
    }

    public void Remove<TTask>( TTask task ) where TTask : ITask
    {
        string displayName = task.DisplayName();
        foreach ( (string id, ScheduledJobDto scheduled) in _storage.GetMonitoringApi().ScheduledJobs( 0, Int32.MaxValue ) )
        {
            if ( scheduled.Job?.Type == typeof( ITaskExecutor )
                 && scheduled.Job.Args[ 0 ] is ITask candidate
                 && candidate.DisplayName() == displayName )
            {
                _jobClient.Delete( id, ScheduledState.StateName );
            }
        }
    }
}
