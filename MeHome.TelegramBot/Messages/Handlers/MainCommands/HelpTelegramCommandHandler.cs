using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class HelpTelegramCommandHandler : ITelegramCommandHandler
{
    public string CommandName => "/help";

    public string GetCommandDescription()
    {
        return "Что может бот";
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        List<(string CommandName, string Description)> commands = ctx.AllCommands
            .Select( x => ( x.CommandName, Description: x.GetCommandDescription() ) )
            .ToList();

        var message = $"Доступные команды:\n* {String.Join( "\n* ", commands.Select( x => $"{x.CommandName}: {x.Description}" ) )}";

        await ctx.SendMessage( message, token );
    }
}