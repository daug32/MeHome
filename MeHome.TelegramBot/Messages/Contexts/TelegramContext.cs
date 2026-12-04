using MeHome.Resources;
using MeHome.Application.Users;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Extensions;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace MeHome.TelegramBot.Messages.Contexts;

public class TelegramContext
{
    public bool NeedAuthentication { get; set; }
    public UserModel? UserModel { get; set; }

    public Update UpdateDto { get; private set; }
    public TelegramActionType ActionType { get; }
    public string Locale => UpdateDto.GetLocale();
    public ITelegramBotResource Resources { get; }
    public long ChatId => UpdateDto.GetChatId() ?? 0;
    public string Message => UpdateDto.Message?.Text ?? String.Empty;
    
    public IUnknownTelegramCommandHandler UnknownCommandHandler { get; }
    public IReadOnlyCollection<ITelegramCommandHandler> AllCommands { get; }
    private readonly Dictionary<string, ITelegramButtonHandler> _allButtons;

    public readonly ITelegramBotClient BotClient;
    public readonly IKeyboardBuilderFactory KeyboardBuilderFactory;

    public TelegramContext( UserModel? userModel, Update updateDto, IServiceProvider serviceProvider )
    {
        UserModel = userModel;
        UpdateDto = updateDto;
        Resources = serviceProvider.GetRequiredService<ITelegramBotResource>();
        
        ActionType =
            !String.IsNullOrWhiteSpace( updateDto.Message?.Text ) ? TelegramActionType.TextMessage :
            !String.IsNullOrWhiteSpace( updateDto.CallbackQuery?.Data ) ? TelegramActionType.ButtonCallback :
            TelegramActionType.Unknown;

        UnknownCommandHandler = serviceProvider.GetRequiredService<IUnknownTelegramCommandHandler>();
        AllCommands = serviceProvider.GetServices<ITelegramCommandHandler>().ToList();
        _allButtons = serviceProvider
            .GetServices<ITelegramButtonHandler>()
            .ToDictionary( x => x.GetType().FullName, x => x );

        BotClient = serviceProvider.GetRequiredService<ITelegramBotClient>();
        KeyboardBuilderFactory = serviceProvider.GetRequiredService<IKeyboardBuilderFactory>();
    }

    public ITelegramCommandHandler? GetTelegramCommand( string? commandName )
    {
        if ( String.IsNullOrWhiteSpace( commandName ) )
        {
            return null;
        }

        return AllCommands.SingleOrDefault( x => x.CommandName == commandName );
    }

    public ITelegramCommandHandler GetTelegramCommand<TTelegramCommand>() where TTelegramCommand : ITelegramCommandHandler
    {
        Type expectedType = typeof ( TTelegramCommand );
        return AllCommands.Single( x => x.GetType() == expectedType );
    }
    
    public ITelegramButtonHandler? GetButtonHandler( string? handlerTypeName )
    {
        if ( String.IsNullOrWhiteSpace( handlerTypeName ) )
        {
            return null;
        }

        _allButtons.TryGetValue( handlerTypeName, out ITelegramButtonHandler? handler );
        return handler;
    }
}