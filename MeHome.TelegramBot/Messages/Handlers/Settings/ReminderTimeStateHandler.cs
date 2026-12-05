using System.Globalization;
using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Settings;

internal sealed class ReminderTimeStateHandler : IBotStateHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public ReminderTimeStateHandler( IUnitOfWork unitOfWork )
    {
        _unitOfWork = unitOfWork;
    }

    public TelegramUserState State => TelegramUserState.WaitingShoppingReminderTime;

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        if ( !TimeOnly.TryParseExact( ctx.Message.Trim(), ["H:mm", "HH:mm"], CultureInfo.InvariantCulture,
                DateTimeStyles.None, out TimeOnly time ) )
        {
            await EditReminderButtonHandler.PromptAsync( ctx, token );
            return;
        }
        var user = ctx.UserModel!.TelegramUser;
        user.Settings.ReminderTimeMsk = time;
        user.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        await ShoppingRemindersButtonHandler.ShowAsync( ctx, token );
    }
}
