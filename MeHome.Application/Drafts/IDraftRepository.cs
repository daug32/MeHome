using MeHome.Application.DataAccess.Repositories;
using MeHome.Entities.Drafts;

namespace MeHome.Application.Drafts;

public interface IDraftRepository : IRepository<Draft>
{
    /// <summary>Finds the owner's first unfinished draft of the given type.</summary>
    Task<Draft?> FirstOrDefaultActiveAsync( long userId, DraftType type, CancellationToken token );

    /// <summary>Finds the owner's unfinished drafts of the given types.</summary>
    Task<List<Draft>> FindAllActiveAsync( long userId, IReadOnlyCollection<DraftType> types, CancellationToken token );
}
