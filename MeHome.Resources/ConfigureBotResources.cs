using Microsoft.Extensions.DependencyInjection;

namespace MeHome.Resources;

/// <summary>Регистрация ресурсов Telegram-бота.</summary>
public static class ConfigureBotResources
{
    /// <summary>Добавляет сервис переводов в контейнер приложения.</summary>
    public static IServiceCollection AddBotResources( this IServiceCollection services )
    {
        return services.AddSingleton<ITelegramBotResource, TelegramBotResource>();
    }
}
