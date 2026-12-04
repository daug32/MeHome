using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class UnknownTelegramCommandHandler : IUnknownTelegramCommandHandler
{
    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        ITelegramCommandHandler helpCommandHandler = ctx.GetTelegramCommand<HelpTelegramCommandHandler>();

        await ctx.SendMessage(
            $"Неизвестная команда. Используй {helpCommandHandler.CommandName}, чтобы узнать, что может бот",
            token );
    }
}