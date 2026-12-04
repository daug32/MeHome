using MeHome.Resources;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.MainCommands;

public class HelpTelegramCommandHandler( ITelegramBotResource resources ) : ITelegramCommandHandler
{
    public string CommandName => "/help";

    public string GetCommandDescription( string locale )
    {
        return resources.Help_Description( locale );
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        List<(string CommandName, string Description)> commands = ctx.AllCommands
            .Select( x => ( x.CommandName, Description: x.GetCommandDescription( ctx.Locale ) ) )
            .ToList();

        string commandList = String.Join( "\n* ", commands.Select( x => $"{x.CommandName}: {x.Description}" ) );
        var message = ctx.Resources.Help_Commands( commandList, ctx.Locale );

        await ctx.SendMessage( message, token );
    }
}