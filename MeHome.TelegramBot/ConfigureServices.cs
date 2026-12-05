using Common.Configuration.Configurations;
using Common.Configuration.Helpers;
using MeHome.Application.Products;
using MeHome.Resources;
using MeHome.TelegramBot.Messages;
using MeHome.TelegramBot.Messages.Authentication;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;
using MeHome.TelegramBot.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

namespace MeHome.TelegramBot;

public static class ConfigureServices
{
    public static IServiceCollection AddTelegram(
        this IServiceCollection serviceCollection,
        IConfiguration configuration )
    {
        TelegramConfiguration telegramConfiguration = configuration.GetConfigurationModel<TelegramConfiguration>();
        ValidateTelegramConfiguration( telegramConfiguration );
        AddTelegramClient( serviceCollection, telegramConfiguration );

        serviceCollection.AddScoped<ITelegramUpdateHandler, TelegramUpdateHandler>();
        serviceCollection.AddScoped<ITelegramAuthenticationService, TelegramAuthenticationService>();
        serviceCollection.AddScoped<ITelegramContextFactory, TelegramContextFactory>();
        serviceCollection.AddScoped<IBotStateHandlerFactory, BotStateHandlerFactory>();
        serviceCollection.AddScoped<FreeBotStateHandler>();
        serviceCollection.AddScoped<IKeyboardBuilderFactory, KeyboardBuilderFactory>();
        serviceCollection.AddScoped<ISendMenuService, SendMenuService>();
        serviceCollection.AddSingleton( TimeProvider.System );
        serviceCollection.AddScoped<ShoppingReminderTask>();
        serviceCollection.AddScoped<ShoppingReminderService>();
        serviceCollection.AddScoped<IShoppingReminderSender, ShoppingReminderSender>();
        serviceCollection.AddBotResources();
        serviceCollection.AddTelegramHandlers();

        serviceCollection.AddHostedService<TelegramPollingService>();

        return serviceCollection;
    }

    private static void AddTelegramClient(
        IServiceCollection serviceCollection,
        TelegramConfiguration telegramConfiguration )
    {
        serviceCollection.AddSingleton( new TelegramPollingOptions() );
        serviceCollection.AddSingleton<ITelegramBotClient>( _ => new TelegramBotClient( telegramConfiguration.BotToken )
        {
            // The long polling request may be held by Telegram for the whole timeout,
            // so the HTTP client must wait a bit longer than the polling timeout.
            Timeout = TimeSpan.FromSeconds( telegramConfiguration.PollingTimeoutSeconds + 15 )
        } );
    }

    private static void ValidateTelegramConfiguration( TelegramConfiguration telegramConfiguration )
    {
        if ( String.IsNullOrWhiteSpace( telegramConfiguration.BotToken ) )
        {
            throw new InvalidOperationException(
                "Telegram:BotToken is empty. Set it in appsettings or via the Telegram__BotToken environment variable." );
        }

        if ( telegramConfiguration.PollingTimeoutSeconds < 0 )
        {
            throw new InvalidOperationException( "Telegram:PollingTimeoutSeconds must not be negative." );
        }
    }
}
