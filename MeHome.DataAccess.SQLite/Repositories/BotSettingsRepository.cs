using MeHome.Application.Telegram;
using MeHome.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeHome.DataAccess.SQLite.Repositories;

internal sealed class BotSettingsRepository : IBotSettingsRepository
{
    private readonly MeHomeDbContext _context;

    public BotSettingsRepository( MeHomeDbContext context )
    {
        _context = context;
    }

    private IQueryable<TelegramUser> DueUsers( TimeOnly time, DateOnly date )
    {
        return _context.Set<TelegramUser>().Where( x => x.TelegramId != null &&
            x.Settings.ReminderTimeMsk == time && x.Settings.LastAttemptDateMsk != date );
    }

    public Task<List<long>> GetDueReminderChatIdsAsync( TimeOnly time, DateOnly date, CancellationToken token )
    {
        return DueUsers( time, date ).Select( x => x.TelegramId!.Value ).ToListAsync( token );
    }

    public async Task<bool> TryClaimReminderAsync( long chatId, TimeOnly time, DateOnly date, CancellationToken token )
    {
        var ids = DueUsers( time, date ).Where( x => x.TelegramId == chatId ).Select( x => x.Id );
        int changed = await _context.Set<BotSettings>().Where( x => ids.Contains( x.TelegramUserId ) )
            .ExecuteUpdateAsync( update => update.SetProperty( x => x.LastAttemptDateMsk, date ), token );
        return changed == 1;
    }
}
