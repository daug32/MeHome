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
            BuildMessage( productDraft, customMessage, ctx ),
            keyboard => keyboard
                .AddButton<ButtonHandler>( ctx.Resources.Common_Yes( ctx.Locale ) )
                .AddButton<ListProductsButtonHandler>( ctx.Resources.Common_No( ctx.Locale ) )
                .AddNewRow()
                .AddButton<StartStepButtonHandler>( ctx.Resources.Create_SelectGroup( ctx.Locale ) ),
            token );
    }

    private static string BuildMessage( CreateProductDraft draft, string? customMessage, TelegramContext ctx )
    {
        string message = ctx.Resources.Create_ConfirmDetails(
            Product.GetPrettyName( draft.Name ),
            draft.ExpirationDays,
            ctx.Resources.Quantity( draft.ActualCount, draft.Unit, ctx.Locale ),
            ctx.Resources.Quantity( draft.RequiredCount, draft.Unit, ctx.Locale ),
            ctx.Resources.TranslateGroup( draft.GroupType, ctx.Locale ),
            ctx.Locale );

        if ( !String.IsNullOrWhiteSpace( customMessage ) )
        {
            return $"{customMessage}\n{message}";
        }
        
        return message;
    }
}