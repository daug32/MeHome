using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

public class EditProductBatchCancellationService : IEditProductBatchCancellationService
{
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public EditProductBatchCancellationService( 
        IDraftService draftService,
        IUnitOfWork unitOfWork )
    {
        _draftService = draftService;
        _unitOfWork = unitOfWork;
    }

    public async Task CancelAsync( TelegramContext ctx, bool sendMessage, CancellationToken token )
    {
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;

        List<Draft> drafts = await _draftService.FindAllDraftsAsync( DraftType.UpdateProduct, token );
        foreach ( Draft draft in drafts )
        {
            await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        }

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