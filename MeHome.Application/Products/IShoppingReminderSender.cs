using MeHome.Entities.Products;

namespace MeHome.Application.Products;

/// <summary>Позиция списка покупок с количеством к покупке.</summary>
public sealed record ShoppingReminderItem
{
    public string Name { get; init; }
    public decimal Quantity { get; init; }
    public ProductUnit Unit { get; init; }

    public ShoppingReminderItem( string Name, decimal Quantity, ProductUnit Unit )
    {
        this.Name = Name;
        this.Quantity = Quantity;
        this.Unit = Unit;
    }

    public void Deconstruct( out string Name, out decimal Quantity, out ProductUnit Unit )
    {
        Name = this.Name;
        Quantity = this.Quantity;
        Unit = this.Unit;
    }
}

/// <summary>Доставляет список покупок в личный чат.</summary>
public interface IShoppingReminderSender
{
    /// <summary>Отправляет позиции и регистрирует ошибку доставки конкретному получателю.</summary>
    Task SendAsync( long chatId, IReadOnlyList<ShoppingReminderItem> items, CancellationToken token );
}
