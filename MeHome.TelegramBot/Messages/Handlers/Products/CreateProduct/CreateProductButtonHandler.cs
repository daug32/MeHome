using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct;

public class CreateProductButtonHandler : ITelegramButtonHandler
{
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;

    public CreateProductButtonHandler( 
        IDraftService draftService, 
        ICreateProductStateCancellationService createProductStateCancellationService )
    {
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        await _createProductStateCancellationService.CancelProductCreationAsync( ctx, false, token );

        ctx.UserModel.TelegramUser.State = TelegramUserState.CreateProduct_WaitingProductName;
        await _draftService.CreateDraft( ctx.UserModel.User.Id, DraftType.CreateProduct, token );

        await ctx.SendMessage( 
            ctx.Resources.Create_EnterName( ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}