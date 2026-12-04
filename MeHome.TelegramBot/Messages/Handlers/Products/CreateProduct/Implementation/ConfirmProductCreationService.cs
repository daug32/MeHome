using MeHome.Application.Drafts.Datas;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._6_FillGroup;
using ButtonHandler = MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._5_Confirmation.ButtonHandler;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;

public class ConfirmProductCreationService : IConfirmProductCreationService
{
    public async Task SendMessageAsync( CreateProductDraft productDraft, string? customMessage, TelegramContext ctx, CancellationToken token )
    {
        await ctx.SendMessage(
            BuildMessage( productDraft, customMessage ),
            keyboard => keyboard
                .AddButton<ButtonHandler>( "Да" )
                .AddButton<ListProductsButtonHandler>( "Нет" )
                .AddNewRow()
                .AddButton<StartStepButtonHandler>( "Указать группу" ),
            token );
    }

    private static string BuildMessage( CreateProductDraft draft, string? customMessage )
    {
        string message = "Вы уверены, что хотите добавить этот продукт?" +
            $"\nНазвание: {Product.GetPrettyName( draft.Name )}" +
            $"\nДней до порчи: {draft.ExpirationDays}" +
            $"\nЗапас: {PrettyPrinter.Print( draft.ActualCount )} из {PrettyPrinter.Print( draft.RequiredCount )}" +
            $"\nГруппа: {ProductGroupTypeDisplay.Translate( draft.GroupType )}";

        if ( !String.IsNullOrWhiteSpace( customMessage ) )
        {
            return $"{customMessage}\n{message}";
        }
        
        return message;
    }
}