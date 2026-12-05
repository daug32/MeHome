namespace MeHome.Entities.Products;

public class SetProductBatchCountCommand
{
    public decimal NewCount { get; }

    public SetProductBatchCountCommand( decimal newCount )
    {
        NewCount = newCount;
    }
}
