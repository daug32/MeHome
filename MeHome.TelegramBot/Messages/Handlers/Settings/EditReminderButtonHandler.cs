using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Settings;

internal sealed class EditReminderButtonHandler : ITelegramButtonHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public EditReminderButtonHandler( IUnitOfWork unitOfWork )
    {
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        ctx.UserModel!.TelegramUser.State = TelegramUserState.WaitingShoppingReminderTime;
        await _unitOfWork.SaveChangesAsync( token );
        await PromptAsync( ctx, token );
    }

    internal static Task PromptAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage(
            ctx.Resources.Settings_Prompt( ctx.Locale ),
            keyboard => keyboard.AddButton<ShoppingRemindersButtonHandler>( ctx.Resources.Common_Cancel( ctx.Locale ) ),
            token );
    }
}
