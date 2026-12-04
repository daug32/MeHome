using System.Text.Json;
using MeHome.Application.Users.Repositories;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;

namespace MeHome.Application.Users.Services;

public class UserActionLoggerService : IUserActionLoggerService
{
    private readonly IUserActionLogRepository _userActionLogRepository;

    public UserActionLoggerService( IUserActionLogRepository userActionLogRepository )
    {
        _userActionLogRepository = userActionLogRepository;
    }

    public Task LogTelegramAuthenticatedAsync( long userId, long chatId, CancellationToken token )
    {
        string value = JsonSerializer.Serialize( new
        {
            ChatId = chatId,
        } );

        return _userActionLogRepository.AddAsync( 
            UserActionLog.Create(
                userId,
                value,
                UserActionLogType.TelegramAuthenticated ), 
            token );
    }

    public Task LogDraftCreatedAsync( long userId, DraftType draftType, CancellationToken token )
    {
        string value = JsonSerializer.Serialize( new
        {
            DraftType = draftType,
        } );

        return _userActionLogRepository.AddAsync(
            UserActionLog.Create(
                userId,
                value,
                UserActionLogType.DraftCreated ),
            token );
    }

    public Task LogDraftCompleted( long userId, long draftId, CancellationToken token )
    {
        string value = JsonSerializer.Serialize( new
        {
            DraftId = draftId,
        } );

        return _userActionLogRepository.AddAsync(
            UserActionLog.Create(
                userId,
                value,
                UserActionLogType.DraftCompleted ),
            token );
    }

    public Task LogDraftUpdatedAsync( 
        long userId, 
        long draftId, 
        string? previousValue, 
        string? newValue,
        CancellationToken token )
    {
        string value = JsonSerializer.Serialize( new
        {
            DraftId = draftId,
            PreviousValue = previousValue,
            NewValue = newValue
        } );

        return _userActionLogRepository.AddAsync(
            UserActionLog.Create(
                userId,
                value,
                UserActionLogType.DraftUpdated ),
            token );
    }

    public Task LogProductRemovedAsync( long userId, Product product, CancellationToken token )
    {
        string value = JsonSerializer.Serialize( new
        {
            ProductId = product.Id,
            Name = product.GetPrettyName()
        } );

        return _userActionLogRepository.AddAsync(
            UserActionLog.Create(
                userId,
                value,
                UserActionLogType.ProductRemoved ),
            token );
    }
}