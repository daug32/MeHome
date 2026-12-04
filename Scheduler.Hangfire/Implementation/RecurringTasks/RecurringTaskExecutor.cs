using Microsoft.Extensions.DependencyInjection;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation.RecurringTasks;

internal sealed class RecurringTaskExecutor( IServiceProvider services ) : IRecurringTaskExecutor
{
    public Task Execute( Type taskType, CancellationToken token )
    {
        var task = (IRecurringTask)services.GetRequiredService( taskType );
        return task.Execute( token );
    }
}
