using MeHome.Entities.Products;

namespace MeHome.Application.Drafts.Datas;

public class AddProductBatchDraft : IDraftData
{
    public ProductUnit Unit { get; set; }
    public long ProductId { get; set; } = 0;
}
