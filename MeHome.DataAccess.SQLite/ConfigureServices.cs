using Common.Configuration.Helpers;
using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Products;
using MeHome.Application.Notes;
using MeHome.Application.Telegram;
using MeHome.Application.Users.Repositories;
using MeHome.DataAccess.SQLite.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.DataAccess.SQLite;

public static class ConfigureServices
{
    public static IServiceCollection AddDataAccess( this IServiceCollection serviceCollection, IConfiguration configuration )
    {
        serviceCollection.AddDbContext<MeHomeDbContext>(
            options => options.UseSqlite( configuration.GetDatabaseConnectionString() ) );

        serviceCollection.AddScoped<IBotSettingsRepository, BotSettingsRepository>();
        serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<ITelegramUserRepository, TelegramUserRepository>();
        serviceCollection.AddScoped<IUserActionLogRepository, UserActionLogRepository>();
        serviceCollection.AddScoped<ITelegramCallbackRepository, TelegramCallbackRepository>();
        serviceCollection.AddScoped<IProductRepository, ProductRepository>();
        serviceCollection.AddScoped<IProductBatchRepository, ProductBatchRepository>();
        serviceCollection.AddScoped<IDraftRepository, DraftRepository>();

        serviceCollection.AddScoped<INoteRepository, NoteRepository>();
        return serviceCollection;
    }
}
