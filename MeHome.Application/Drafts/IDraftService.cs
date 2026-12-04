using MeHome.Application.Drafts.Datas;
using MeHome.Entities.Drafts;

namespace MeHome.Application.Drafts;

public interface IDraftService
{
    public Task<List<Draft>> FindAllDraftsAsync( DraftType draftType, CancellationToken token );
    public Task<Draft?> FindDraftAsync( DraftType draftType, CancellationToken token );
    public TData? DeserializeDraft<TData>( Draft? draft ) where TData : class, IDraftData;
    public Task<Draft> CreateDraft( long userId, DraftType draftType, CancellationToken token );
    public Task<Draft> CreateDraft<TData>( long userId, DraftType draftType, TData data, CancellationToken token ) where TData : class, IDraftData;
    public Task UpdateDraft<TData>( long userId, Draft draft, TData newData, CancellationToken token ) where TData : class, IDraftData;
    Task CompleteDraftAsync( long userId, Draft draft, CancellationToken token );
}