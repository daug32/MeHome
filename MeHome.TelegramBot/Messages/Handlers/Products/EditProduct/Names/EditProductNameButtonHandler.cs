using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Names;

public class EditProductNameButtonHandler : ITelegramButtonHandler
{
    public class InlineData
    {
        public long ProductId { get; set; }
    }

    private readonly IUnitOfWork _unitOfWork;
    private readonly IDraftService _draftService;
    private readonly IEditProductCancellationService _editProductCancellationService;

    public EditProductNameButtonHandler( 
        IUnitOfWork unitOfWork,
        IDraftService draftService, 
        IEditProductCancellationService editProductCancellationService )
    {
        _unitOfWork = unitOfWork;
        _draftService = draftService;
        _editProductCancellationService = editProductCancellationService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out InlineData? data ) )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.UpdateProduct_WaitingProductName;
        await _draftService.CreateDraft(
            ctx.UserModel.User.Id,
            DraftType.UpdateProduct, 
            new UpdateProductDraft()
            {
                ProductId = data.ProductId 
            }, 
            token );
        await _unitOfWork.SaveChangesAsync( token );

        await ctx.SendMessage(
            ctx.Resources.Edit_EnterName( ctx.Locale ),
            keyboard => keyboard.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}