using MeHome.Application.Telegram;
using MeHome.Entities.Products;

namespace MeHome.Application.Products;

/// <summary> Отправляет персональные напоминания о недостающем запасе продуктов. </summary>
public sealed class ShoppingReminderService
{
    private static readonly TimeZoneInfo Moscow = TimeZoneInfo.FindSystemTimeZoneById( "Europe/Moscow" );
    private readonly IProductBatchRepository _batches;
    private readonly IBotSettingsRepository _botSettings;

    private readonly TimeProvider _clock;
    private readonly IProductRepository _products;
    private readonly IShoppingReminderSender _sender;

    public ShoppingReminderService(
        TimeProvider clock,
        IBotSettingsRepository botSettings,
        IProductRepository products,
        IProductBatchRepository batches,
        IShoppingReminderSender sender )
    {
        _clock = clock;
        _botSettings = botSettings;
        _products = products;
        _batches = batches;
        _sender = sender;
    }

    /// <summary> Проверяет расписание на текущую московскую минуту и рассылает список покупок. </summary>
    public async Task RunAsync( CancellationToken token )
    {
        DateTimeOffset now = TimeZoneInfo.ConvertTime( _clock.GetUtcNow(), Moscow );

        List<long> recipients = await _botSettings.GetDueReminderChatIdsAsync(
            new TimeOnly( now.Hour, now.Minute ),
            DateOnly.FromDateTime( now.DateTime ),
            token );
        if ( recipients.Count == 0 )
        {
            return;
        }

        List<Product> required = await _products.FindAsync( x => x.RequiredCount > 0, token );
        List<long> ids = required.Select( x => x.Id ).ToList();
        List<ProductBatch> stock = await _batches.FindAsync( x => ids.Contains( x.ProductId ) && x.Count > 0, token );
        ILookup<long, ProductBatch> byProduct = stock.ToLookup( x => x.ProductId );
        List<ShoppingReminderItem> missing = required.OrderBy( x => x.Name )
            .Select( x => new ShoppingReminderItem( x.GetPrettyName(), x.RequiredCount - byProduct[x.Id].Sum( b => b.Count ), x.Unit ) )
            .Where( x => x.Quantity > 0 )
            .ToList();
        if ( missing.Count == 0 )
        {
            return;
        }

        foreach ( long chatId in recipients )
        {
            if ( await _botSettings.TryClaimReminderAsync(
                    chatId,
                    new TimeOnly( now.Hour, now.Minute ),
                    DateOnly.FromDateTime( now.DateTime ),
                    token ) )
            {
                await _sender.SendAsync( chatId, missing, token );
            }
        }
    }
}
