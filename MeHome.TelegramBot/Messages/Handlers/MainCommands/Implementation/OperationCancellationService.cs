using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

public class OperationCancellationService : IOperationCancellationService
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    private static readonly HashSet<DraftType> CancellableDraftTypes =
    [
        DraftType.CreateProduct,
        DraftType.UpdateProduct,
        DraftType.AddProductBatch,
        DraftType.RemoveProductBatch
    ];

    public OperationCancellationService( IDraftRepository draftRepository, IDraftService draftService, IUnitOfWork unitOfWork )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _unitOfWork = unitOfWork;
    }

    public async Task CancelAsync( TelegramContext ctx, CancellationToken token )
    {
        List<Draft> drafts = await _draftRepository.FindAsync(
            x => x.IsCompleted == false && CancellableDraftTypes.Contains( x.Type ), 
            token );
        foreach ( Draft draft in drafts )
        {
            await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        }
        
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
    }
}