using MeHome.Application.Drafts.Datas;
using MeHome.Entities.Drafts;

namespace MeHome.Application.Drafts;

public interface IDraftService
{
    TData? DeserializeDraft<TData>( Draft? draft ) where TData : class, IDraftData;
    Task<Draft> CreateDraft( long userId, DraftType draftType, CancellationToken token );
    Task<Draft> CreateDraft<TData>( long userId, DraftType draftType, TData data, CancellationToken token ) where TData : class, IDraftData;
    Task UpdateDraft<TData>( long userId, Draft draft, TData newData, CancellationToken token ) where TData : class, IDraftData;
    Task CompleteDraftAsync( long userId, Draft draft, CancellationToken token );
}
