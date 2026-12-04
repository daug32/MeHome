using Microsoft.Extensions.DependencyInjection;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation.Tasks;

internal sealed class TaskExecutor( IServiceProvider services ) : ITaskExecutor
{
    public Task Execute<TTask>( TTask task, CancellationToken token ) where TTask : ITask
    {
        return services.GetRequiredService<ITaskHandler<TTask>>().Handle( task, token );
    }

    public Task ExecuteWithoutRetries<TTask>( TTask task, CancellationToken token ) where TTask : ITask
    {
        return Execute( task, token );
    }
}
