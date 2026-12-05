using System.CommandLine;

namespace MeHome.Console.Cli;

public static class CommandExtensions
{
    public static Command SetAction( this Command command, Func<CancellationToken, Task> func )
    {
        command.SetAction( ( _, cancellationToken ) => func( cancellationToken ) );
        return command;
    }
}
