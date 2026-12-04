using Telegram.Bot.Types.ReplyMarkups;

namespace MeHome.TelegramBot.Messages.Common;

public interface IKeyboardBuilderFactory
{
    public interface IBuilder : IDisposable
    {
        IBuilder AddButton<TButtonHandler>( string text ) where TButtonHandler : class, ITelegramButtonHandler;
        IBuilder AddButton<TButtonHandler, TData>( string? text, TData data ) where TButtonHandler : class, ITelegramButtonHandler;
        IBuilder AddNewRow();
        Task<InlineKeyboardMarkup> BuildAsync( CancellationToken token );
    }
    
    IBuilder CreateBuilder();

    Task<InlineKeyboardMarkup> CreateMenuKeyboardAsync( string locale, CancellationToken token );
}