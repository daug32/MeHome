using MeHome.Entities.Drafts;
using MeHome.Entities.Products;

namespace MeHome.Application.Users.Services;

public interface IUserActionLoggerService
{
    Task LogTelegramAuthenticatedAsync( long userId, long chatId, CancellationToken token );

    Task LogDraftCreatedAsync( long userId, DraftType draftType, CancellationToken token );
    Task LogDraftCompleted( long userId, long draftId, CancellationToken token );
    Task LogDraftUpdatedAsync( long userId, long draftId, string? previousValue, string? newValue, CancellationToken token );

    Task LogProductRemovedAsync( long userId, Product product, CancellationToken token );
}
