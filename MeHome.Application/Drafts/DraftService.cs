using System.Text.Json;
using MeHome.Application.DataAccess;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Users.Services;
using MeHome.Entities.Drafts;

namespace MeHome.Application.Drafts;

public class DraftService : IDraftService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserActionLoggerService _userActionLoggerService;
    private readonly IDraftRepository _draftRepository;

    public DraftService( IUnitOfWork unitOfWork, IUserActionLoggerService userActionLoggerService, IDraftRepository draftRepository )
    {
        _unitOfWork = unitOfWork;
        _userActionLoggerService = userActionLoggerService;
        _draftRepository = draftRepository;
    }

    public TData? DeserializeDraft<TData>( Draft? draft ) where TData : class, IDraftData
    {
        if ( String.IsNullOrWhiteSpace( draft?.JsonValue ) )
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<TData>( draft.JsonValue );
        }
        catch
        {
            return null;
        }
    }

    public async Task<Draft> CreateDraft( long userId, DraftType draftType, CancellationToken token )
    {
        Draft draft = new Draft( userId, draftType );
        await _draftRepository.AddAsync( draft, token );
        await _userActionLoggerService.LogDraftCreatedAsync( userId, draftType, token );
        await _unitOfWork.SaveChangesAsync( token );

        return draft;
    }

    public async Task<Draft> CreateDraft<TData>( long userId, DraftType draftType, TData data, CancellationToken token ) where TData : class, IDraftData
    {
        Draft draft = new Draft( userId, draftType );
        draft.Update( new UpdateDraftCommand( JsonSerializer.Serialize( data ) ) );
        
        await _draftRepository.AddAsync( draft, token );
        await _userActionLoggerService.LogDraftCreatedAsync( userId, draftType, token );
        await _unitOfWork.SaveChangesAsync( token );

        return draft;
    }

    public async Task CompleteDraftAsync( long userId, Draft draft, CancellationToken token )
    {
        EnsureOwner( userId, draft );
        draft.Update( new CompleteDraftCommand() );
        await _userActionLoggerService.LogDraftCompleted( userId, draft.Id, token );
        await _unitOfWork.SaveChangesAsync( token );
    }

    public async Task UpdateDraft<TData>( long userId, Draft draft, TData newData, CancellationToken token ) where TData : class, IDraftData
    {
        EnsureOwner( userId, draft );
        string? previousValue = draft.JsonValue;

        try
        {
            draft.Update( new UpdateDraftCommand( JsonSerializer.Serialize( newData ) ) );
        }
        catch
        {
            return;
        }

        await _userActionLoggerService.LogDraftUpdatedAsync(
            userId, 
            draft.Id,
            previousValue, 
            draft.JsonValue,
            token );
        await _unitOfWork.SaveChangesAsync( token );
    }

    private static void EnsureOwner( long userId, Draft draft )
    {
        if ( draft.UserId != userId )
        {
            throw new InvalidOperationException( "The draft belongs to another user." );
        }
    }
}
