using MeHome.Console.UseCases.Users;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.Console.UseCases;

public static class ConfigureUseCases
{
    public static IServiceCollection AddUseCases( this IServiceCollection serviceCollection )
    {
        serviceCollection.AddScoped<CreateRegistrationLinkCommandHandler>();
        serviceCollection.AddScoped<CreateUserCommandHandler>();
        serviceCollection.AddScoped<DeleteUserCommandHandler>();
        serviceCollection.AddScoped<ListUsersQueryHandler>();
        return serviceCollection;
    } 
}