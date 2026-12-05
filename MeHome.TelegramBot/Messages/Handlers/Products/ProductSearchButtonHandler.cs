using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products;

public class ProductSearchButtonHandler : ITelegramButtonHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOperationCancellationService _cancellation;

    public ProductSearchButtonHandler( IUnitOfWork unitOfWork, IOperationCancellationService cancellation )
    {
        _unitOfWork = unitOfWork;
        _cancellation = cancellation;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        TelegramUser user = ctx.UserModel!.TelegramUser;
        if ( user.State != TelegramUserState.Free )
        {
            await _cancellation.CancelAsync( ctx, token );
        }
        user.State = TelegramUserState.WaitingProductSearchQuery;
        await _unitOfWork.SaveChangesAsync( token );
        await ctx.SendMessage( ctx.Resources.Products_SearchPrompt( ctx.Locale ),
            keyboard => keyboard.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ), token );
    }
}
