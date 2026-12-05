using Microsoft.Extensions.DependencyInjection;
using Scheduler.Interfaces;

namespace Scheduler.Hangfire.Implementation.RecurringTasks;

internal sealed class RecurringTaskExecutor : IRecurringTaskExecutor
{
    private readonly IServiceProvider _services;

    public RecurringTaskExecutor( IServiceProvider services )
    {
        _services = services;
    }

    public Task Execute( Type taskType, CancellationToken token )
    {
        var task = ( IRecurringTask )_services.GetRequiredService( taskType );
        return task.Execute( token );
    }
}
