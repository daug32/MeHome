using System.CommandLine;
using MeHome.Console.UseCases.Users;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.Console.Cli;

public sealed class CliBuilder
{
    private readonly IServiceProvider _serviceProvider;

    public CliBuilder( IServiceProvider serviceProvider )
    {
        _serviceProvider = serviceProvider;
    }

    public RootCommand Build()
    {
        return new RootCommand( "MeHome CLI" )
        {
            new Command( "users", "Manage users." )
            {
                new Command( "create", "Create a new user" ).SetAction( ct => GetService<CreateUserCommandHandler>().HandleAsync( ct ) ),
                new Command( "delete", "Delete an existent user" ).SetAction( ct => GetService<DeleteUserCommandHandler>().HandleAsync( ct ) ),
                new Command( "list", "List existent users" ).SetAction( ct => GetService<ListUsersQueryHandler>().HandleAsync( ct ) ),
                new Command( "tg-link", "Create a new telegram registration link" ).SetAction( ct => GetService<CreateRegistrationLinkCommandHandler>().HandleAsync( ct ) ),
            }
        };
    }

    private TService GetService<TService>()
        where TService : notnull
    {
        return _serviceProvider.GetRequiredService<TService>();
    }
}
