using MeHome.Application.Drafts;
using MeHome.Application.Users.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.Application;

public static class ConfigureApplication
{
    public static IServiceCollection AddApplication( this IServiceCollection serviceCollection )
    {
        serviceCollection.AddScoped<ICreateUserService, CreateUserService>();
        serviceCollection.AddScoped<IUserModelLoaderService, UserModelLoaderService>();
        serviceCollection.AddScoped<IUserActionLoggerService, UserActionLoggerService>();
        serviceCollection.AddScoped<IDraftService, DraftService>();
        serviceCollection.AddScoped<Notes.NoteWorkflow>();
        return serviceCollection;
    }
}
