using MeHome.Application.DataAccess;
using MeHome.Entities;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;

namespace MeHome.TelegramBot.Messages.Handlers.Settings;

internal sealed class BotSettingsButtonHandler : ITelegramButtonHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public BotSettingsButtonHandler( IUnitOfWork unitOfWork )
    {
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        ctx.UserModel!.TelegramUser.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        await ctx.SendMessage( ctx.Resources.Settings_Menu( ctx.Locale ), keyboard => keyboard
            .AddButton<ShoppingRemindersButtonHandler>( ctx.Resources.Settings_ShoppingReminders( ctx.Locale ) )
            .AddNewRow().AddButton<MenuButtonHandler>( ctx.Resources.Menu_BackToMenu( ctx.Locale ) ), token );
    }
}
