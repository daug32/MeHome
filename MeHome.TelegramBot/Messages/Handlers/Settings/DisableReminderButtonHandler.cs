using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Settings;

internal sealed class DisableReminderButtonHandler : ITelegramButtonHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public DisableReminderButtonHandler( IUnitOfWork unitOfWork )
    {
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        var user = ctx.UserModel!.TelegramUser;
        user.Settings.ReminderTimeMsk = null;
        user.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        await ShoppingRemindersButtonHandler.ShowAsync( ctx, token );
    }
}
