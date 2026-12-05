using MeHome.Entities.Products;

namespace MeHome.Application.Drafts.Datas;

public class CreateProductDraft : IDraftData
{
    public ProductUnit Unit { get; set; }
    public string? Name { get; set; } = null;
    public int ExpirationDays { get; set; } = 0;
    public decimal RequiredCount { get; set; } = 0;
    public decimal ActualCount { get; set; } = 0;
    public ProductGroupType GroupType { get; set; } = ProductGroupType.Other;
}
