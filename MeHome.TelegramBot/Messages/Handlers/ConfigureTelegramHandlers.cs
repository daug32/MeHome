using Common.Assemblies;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;
using MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace MeHome.TelegramBot.Messages.Handlers;

public static class ConfigureTelegramHandlers
{
    public static IServiceCollection AddTelegramHandlers( this IServiceCollection services )
    {
        // Button handlers
        IEnumerable<Type> buttonHandlers = AssemblyScanner.GetImplementations(
            typeof( ConfigureTelegramHandlers ).Assembly,
            typeof( ITelegramButtonHandler ) );
        services.AddImplementations( typeof( ITelegramButtonHandler ), buttonHandlers );

        // Command handlers
        IEnumerable<Type> commandHandlers = AssemblyScanner.GetImplementations(
            typeof( ConfigureTelegramHandlers ).Assembly,
            typeof( ITelegramCommandHandler ) );
        services.AddImplementations( typeof( ITelegramCommandHandler ), commandHandlers );
        services.AddScoped<IUnknownTelegramCommandHandler, UnknownTelegramCommandHandler>();

        // State handlers
        services.AddScoped<FreeBotStateHandler>();
        IEnumerable<Type> stateHandlers = AssemblyScanner.GetImplementations(
            typeof( ConfigureTelegramHandlers ).Assembly,
            typeof( IBotStateHandler ) );
        services.AddImplementations( typeof( IBotStateHandler ), stateHandlers );

        // Other
        services.AddScoped<IOperationCancellationService, OperationCancellationService>();

        services.AddScoped<Notes.NotesScreens>();

        // Products
        services.AddScoped<Products.CreateProduct._2_FillExpirationDays.IStepHandler, Products.CreateProduct._2_FillExpirationDays.StepHandler>();
        services.AddScoped<Products.CreateProduct._3_FillRequiredCount.IStepHandler, Products.CreateProduct._3_FillRequiredCount.StepHandler>();
        services.AddScoped<Products.CreateProduct._4_FillActualCount.IStepHandler, Products.CreateProduct._4_FillActualCount.StepHandler>();
        services.AddScoped<IRemoveProductByDateStepHandler, RemoveProductByDateStepHandler>();
        services.AddScoped<ISetProductBatchCountByDateStepHandler, SetProductBatchCountByDateStepHandler>();
        services.AddScoped<Products.AddProductBatch.IStepHandler, Products.AddProductBatch.StepHandler>();
        services.AddScoped<Products.EditProduct.ExpirationDays.IStepHandler, Products.EditProduct.ExpirationDays.StepHandler>();
        services.AddScoped<Products.EditProduct.RequiredCount.IStepHandler, Products.EditProduct.RequiredCount.StepHandler>();

        services.AddScoped<ICreateProductStateCancellationService, CreateProductStateCancellationService>();
        services.AddScoped<IConfirmProductCreationService, ConfirmProductCreationService>();
        services.AddScoped<ISendProductsListService, SendProductsListService>();
        services.AddScoped<IProductPrinter, ProductPrinter>();
        services.AddScoped<IEditProductCancellationService, EditProductCancellationService>();
        services.AddScoped<IEditProductMessageSender, EditProductMessageSender>();
        services.AddScoped<IEditProductBatchCancellationService, EditProductBatchCancellationService>();

        return services;
    }
}
