using MeHome.Application.Products;
using Scheduler.Interfaces;

namespace MeHome.TelegramBot.Services;

internal sealed class ShoppingReminderTask : IRecurringTask
{
    private readonly ShoppingReminderService _reminders;

    public ShoppingReminderTask( ShoppingReminderService reminders )
    {
        _reminders = reminders;
    }

    public Task Execute( CancellationToken token )
    {
        return _reminders.RunAsync( token );
    }
}
