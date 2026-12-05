using Microsoft.Extensions.DependencyInjection;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation.Tasks;

internal sealed class TaskExecutor : ITaskExecutor
{
    private readonly IServiceProvider _services;

    public TaskExecutor( IServiceProvider services )
    {
        _services = services;
    }

    public Task Execute<TTask>( TTask task, CancellationToken token ) where TTask : ITask
    {
        return _services.GetRequiredService<ITaskHandler<TTask>>().Handle( task, token );
    }

    public Task ExecuteWithoutRetries<TTask>( TTask task, CancellationToken token ) where TTask : ITask
    {
        return Execute( task, token );
    }
}
