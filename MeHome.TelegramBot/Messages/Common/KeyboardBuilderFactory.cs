using MeHome.Resources;
using MeHome.Application.DataAccess;
using MeHome.Application.Telegram;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Handlers.Products;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot.Types.ReplyMarkups;

namespace MeHome.TelegramBot.Messages.Common;

public class KeyboardBuilderFactory : IKeyboardBuilderFactory
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    private readonly ITelegramBotResource _resources;

    public KeyboardBuilderFactory( ITelegramBotResource resources, IServiceScopeFactory serviceScopeFactory )
    {
        _resources = resources;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public IKeyboardBuilderFactory.IBuilder CreateBuilder()
    {
        // Кастомный скоп используется, чтобы изолировать сохранение unitOfWork'ом callback'ов от сохранения других объектов
        // В основном скопе могут поменяться данные, мы не всегда хотим их сохранять в БД (например, в случае обработки ошибок)
        // Значит, нужно сделать другой скоп, в котором callback может быть сохранен без риска сохранить ненужные данные
        return new Builder( _serviceScopeFactory.CreateScope() );
    }

    public Task<InlineKeyboardMarkup> CreateMenuKeyboardAsync( string locale, CancellationToken token )
    {
        return CreateBuilder()
            .AddButton<ListProductsButtonHandler>( _resources.Products_View( locale ) )
            .AddNewRow().AddButton<Handlers.Settings.BotSettingsButtonHandler>( _resources.Settings_Title( locale ) )
            .BuildAsync( token );
    }

    public class Builder : IKeyboardBuilderFactory.IBuilder
    {
        private readonly ITelegramCallbackRepository _telegramCallbackRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScope _scope;

        private readonly List<List<(string Text, TelegramCallback Callback)>> _buttonsRows = new();

        public Builder( IServiceScope scope )
        {
            _scope = scope;
            _telegramCallbackRepository = scope.ServiceProvider.GetRequiredService<ITelegramCallbackRepository>();
            _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        }

        public IKeyboardBuilderFactory.IBuilder AddButton<TButtonHandler>( string text ) 
            where TButtonHandler : class, ITelegramButtonHandler
        {
            if ( _buttonsRows.Count == 0 )
            {
                _buttonsRows.Add( new List<(string Text, TelegramCallback Callback)>() );
            } 
            
            _buttonsRows.Last().Add( ( text, TelegramCallback.Create<TButtonHandler>() ) );
            return this;
        }

        public IKeyboardBuilderFactory.IBuilder AddButton<TButtonHandler, TData>( string? text, TData data )
            where TButtonHandler : class, ITelegramButtonHandler
        {
            if ( _buttonsRows.Count == 0 )
            {
                _buttonsRows.Add( new List<(string Text, TelegramCallback Callback)>() );
            } 
            
            _buttonsRows.Last().Add( ( text, TelegramCallback.Create<TButtonHandler, TData>( data ) ) );
            return this;
        }

        public IKeyboardBuilderFactory.IBuilder AddNewRow() 
        {
            _buttonsRows.Add( new List<(string Text, TelegramCallback Callback)>() );
            return this;
        }

        public async Task<InlineKeyboardMarkup> BuildAsync( CancellationToken token )
        {
            var callbacks = new List<TelegramCallback>();
            var buttons = new List<List<InlineKeyboardButton>>();

            foreach ( List<(string Text, TelegramCallback Callback)> row in _buttonsRows )
            {
                if ( !row.Any() )
                {
                    continue;
                }

                var telegramRow = new List<InlineKeyboardButton>();
                foreach ( var button in row )
                {
                    callbacks.Add( button.Callback );
                    telegramRow.Add( InlineKeyboardButton.WithCallbackData( button.Text, button.Callback.Id ) );   
                }
                
                buttons.Add( telegramRow );
            }
            
            await _telegramCallbackRepository.AddAsync( callbacks, token );
            await _unitOfWork.SaveChangesAsync( token );
            
            return new InlineKeyboardMarkup( buttons );
        }

        public void Dispose()
        {
            _scope.Dispose();
        }
    }
}
