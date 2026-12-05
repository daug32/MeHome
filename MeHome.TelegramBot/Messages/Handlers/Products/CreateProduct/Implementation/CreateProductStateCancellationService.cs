using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

public class CreateProductStateCancellationService : ICreateProductStateCancellationService
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductStateCancellationService( IUnitOfWork unitOfWork, IDraftRepository draftRepository, IDraftService draftService )
    {
        _unitOfWork = unitOfWork;
        _draftRepository = draftRepository;
        _draftService = draftService;
    }

    public async Task CancelProductCreationAsync( TelegramContext ctx, bool sendMessage, CancellationToken token )
    {
        List<Draft> drafts = await _draftRepository.FindAllActiveAsync( ctx.UserModel.User.Id, [ DraftType.CreateProduct ], token );
        foreach ( Draft draft in drafts )
        {
            await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );

        if ( sendMessage )
        {
            await ctx.SendMessage(
                ctx.Resources.Draft_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
        }
    }
}
