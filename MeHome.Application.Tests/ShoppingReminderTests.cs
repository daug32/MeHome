using System.Linq.Expressions;
using MeHome.Application.Products;
using MeHome.Application.Telegram;
using MeHome.Entities.Products;
using Moq;

namespace MeHome.Application.Tests;

public sealed class ShoppingReminderTests
{
    [Theory]
    [InlineData( 14, 17, 4 )]
    [InlineData( 21, 0, 5 )]
    public async Task SendsFractionalDeficitToClaimedChatOnMoscowDate( int utcHour, int localHour, int day )
    {
        var clock = new FixedClock( new DateTimeOffset( 2026, 12, 4, utcHour, 43, 29, TimeSpan.Zero ) );
        var time = new TimeOnly( localHour, 43 );
        var date = new DateOnly( 2026, 12, day );
        var botSettings = new Mock<IBotSettingsRepository>( MockBehavior.Strict );
        botSettings.Setup( x => x.GetDueReminderChatIdsAsync( time, date, default ) ).ReturnsAsync( [11, 12] );
        botSettings.Setup( x => x.TryClaimReminderAsync( 11, time, date, default ) ).ReturnsAsync( false );
        botSettings.Setup( x => x.TryClaimReminderAsync( 12, time, date, default ) ).ReturnsAsync( true );
        var sender = new Mock<IShoppingReminderSender>( MockBehavior.Strict );
        sender.Setup( x => x.SendAsync( 12, It.Is<IReadOnlyList<ShoppingReminderItem>>( items =>
            items.Count == 1 && items[0] == new ShoppingReminderItem( "Мука", 0.25m, ProductUnit.Gram ) ), default ) )
            .Returns( Task.CompletedTask ).Verifiable();

        await BuildService( clock, botSettings.Object, sender.Object, 0.75m ).RunAsync( default );

        sender.Verify();
    }

    [Fact]
    public async Task FullStockSkipsDelivery()
    {
        var botSettings = new Mock<IBotSettingsRepository>( MockBehavior.Strict );
        botSettings.Setup( x => x.GetDueReminderChatIdsAsync( It.IsAny<TimeOnly>(), It.IsAny<DateOnly>(), default ) )
            .ReturnsAsync( [11] );
        await BuildService( TimeProvider.System, botSettings.Object,
            new Mock<IShoppingReminderSender>( MockBehavior.Strict ).Object, 1m ).RunAsync( default );
    }

    private static ShoppingReminderService BuildService( TimeProvider clock, IBotSettingsRepository botSettings,
        IShoppingReminderSender sender, decimal stock )
    {
        var product = new Product( "мука", 1, ProductUnit.Gram ) { Id = 1 };
        product.Update( new UpdateProductCommand( "мука", 0, 1m, ProductGroupType.Other ) );
        var products = new Mock<IProductRepository>();
        products.Setup( x => x.FindAsync( It.IsAny<Expression<Func<Product, bool>>>(), default ) )
            .ReturnsAsync( [product] );
        var batches = new Mock<IProductBatchRepository>();
        batches.Setup( x => x.FindAsync( It.IsAny<Expression<Func<ProductBatch, bool>>>(), default ) )
            .ReturnsAsync( [new ProductBatch( product.Id, stock )] );
        return new ShoppingReminderService( clock, botSettings, products.Object, batches.Object, sender );
    }

    private sealed class FixedClock : TimeProvider
    {
        private readonly DateTimeOffset _now;

        public FixedClock( DateTimeOffset now )
        {
            _now = now;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _now;
        }
    }
}
