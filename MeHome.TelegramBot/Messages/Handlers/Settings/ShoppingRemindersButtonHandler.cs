using System.Globalization;
using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Settings;

internal sealed class ShoppingRemindersButtonHandler : ITelegramButtonHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public ShoppingRemindersButtonHandler( IUnitOfWork unitOfWork )
    {
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        ctx.UserModel!.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        await ShowAsync( ctx, token, sendNewMessage: true );
    }

    internal static Task ShowAsync( TelegramContext ctx, CancellationToken token, bool sendNewMessage = false )
    {
        TimeOnly? time = ctx.UserModel!.TelegramUser.Settings.ReminderTimeMsk;
        string status = time.HasValue
            ? ctx.Resources.Settings_Enabled( time.Value.ToString( "HH:mm", CultureInfo.InvariantCulture ), ctx.Locale )
            : ctx.Resources.Settings_Disabled( ctx.Locale );

        return ctx.SendMessage( status, keyboard =>
        {
            keyboard.AddButton<EditReminderButtonHandler>( ctx.Resources.Settings_Edit( ctx.Locale ) );
            if ( time.HasValue )
            {
                keyboard.AddNewRow().AddButton<DisableReminderButtonHandler>( ctx.Resources.Settings_Disable( ctx.Locale ) );
            }
            return keyboard.AddNewRow().AddButton<BotSettingsButtonHandler>( ctx.Resources.Settings_Back( ctx.Locale ) );
        }, token, sendNewMessage );
    }
}
