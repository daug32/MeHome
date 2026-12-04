using MeHome.Entities.Products;

namespace MeHome.Application.Drafts.Datas;

/// <summary>Показанный пользователю остаток и введённые данные смены единицы учёта.</summary>
public class ChangeProductUnitDraft : IDraftData
{
    public long ProductId { get; set; }
    public ProductUnit OriginalUnit { get; set; }
    public ProductUnit NewUnit { get; set; }
    public decimal OriginalCount { get; set; }
    public decimal? NewCount { get; set; }
    public int? LastUpdateId { get; set; }
}
