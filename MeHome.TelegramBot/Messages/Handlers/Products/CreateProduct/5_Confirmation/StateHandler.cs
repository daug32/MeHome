using MeHome.Entities;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._5_Confirmation;

public class StateHandler : IBotStateHandler
{
    public TelegramUserState State { get; } = TelegramUserState.CreateProduct_WaitingConfirmation;

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        await ctx.SendMessage( 
            ctx.Resources.Create_ConfirmPrompt( ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}