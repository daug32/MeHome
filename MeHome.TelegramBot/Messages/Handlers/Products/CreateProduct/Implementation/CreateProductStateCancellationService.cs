using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

public class CreateProductStateCancellationService : ICreateProductStateCancellationService
{
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductStateCancellationService( IUnitOfWork unitOfWork, IDraftService draftService )
    {
        _unitOfWork = unitOfWork;
        _draftService = draftService;
    }

    public async Task CancelProductCreationAsync( TelegramContext ctx, bool sendMessage, CancellationToken token )
    {
        List<Draft> drafts = await _draftService.FindAllDraftsAsync( DraftType.CreateProduct, token );
        foreach ( Draft draft in drafts )
        {
            await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );

        if ( sendMessage )
        {
            await ctx.SendMessage(
                "Черновик продукта не найден. Давайте начнем с начала",
                x => x.AddButton<ListProductsButtonHandler>( "« Назад к продуктам" ),
                token );
        }
    }
}