using MeHome.Resources;
using MeHome.Application.DataAccess;
using MeHome.Application.Telegram;
using MeHome.Application.Users.Repositories;
using MeHome.Application.Users.Services;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Extensions;
using Telegram.Bot;
using Telegram.Bot.Types;
using User = MeHome.Entities.User;

namespace MeHome.TelegramBot.Messages.Authentication;

public class TelegramAuthenticationService : ITelegramAuthenticationService
{
    private readonly ITelegramUserRepository _telegramUserRepository;
    private readonly ITelegramBotClient _telegramBotClient;
    private readonly IKeyboardBuilderFactory _keyboardBuilderFactory;
    private readonly IUserActionLoggerService _userActionLoggerService;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly ITelegramBotResource _resources;

    public TelegramAuthenticationService(
        ITelegramBotResource resources,
        ITelegramUserRepository telegramUserRepository,
        ITelegramBotClient telegramBotClient, 
        IUserActionLoggerService userActionLoggerService,
        IUnitOfWork unitOfWork, 
        IUserRepository userRepository, 
        IKeyboardBuilderFactory keyboardBuilderFactory )
    {
        _resources = resources;
        _telegramUserRepository = telegramUserRepository;
        _telegramBotClient = telegramBotClient;
        _userActionLoggerService = userActionLoggerService;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _keyboardBuilderFactory = keyboardBuilderFactory;
    }

    public async Task<bool> AuthenticateAsync( Update updateDto, CancellationToken token )
    {
        string message = updateDto.Message?.Text ?? String.Empty;
        long chatId = updateDto.GetChatId() ?? 0;

        bool isAuthenticationRequested = message.StartsWith( "/start " );
        if ( isAuthenticationRequested )
        {
            return await AuthenticateInternalAsync( message, chatId, updateDto.GetLocale(), token );
        }
     
        return await _telegramUserRepository.AnyAsync( x => x.TelegramId == chatId, token );
    }

    private async Task<bool> AuthenticateInternalAsync( string message, long chatId, string locale, CancellationToken token )
    {
        string registrationKey = message.Replace( "/start ", "" ).Trim();
        TelegramUser? tgUser = await _telegramUserRepository.FirstOrDefaultAsync( x => x.RegistrationKey == registrationKey, token );
        if ( tgUser is null )
        {
            return false;
        }

        if ( !tgUser.HasActiveRegistrationLink() )
        {
            return false;
        }

        if ( tgUser.TelegramId != null && tgUser.TelegramId != chatId )
        {
            await _telegramBotClient.SendMessage( tgUser.TelegramId, _resources.Registration_AnotherUser( "ru" ), cancellationToken: token );
        }

        tgUser.Update( new UseTelegramRegistrationLinkCommand( chatId ) );
        await _userActionLoggerService.LogTelegramAuthenticatedAsync( tgUser.UserId, chatId, token );
        await _unitOfWork.SaveChangesAsync( token );

        User user = await _userRepository.SingleAsync( x => x.Id == tgUser.UserId, token );

        await _telegramBotClient.SendMessage( 
            chatId, 
            _resources.Registration_Completed( user.Username, locale ),
            replyMarkup: await _keyboardBuilderFactory.CreateMenuKeyboardAsync( locale, token ),
            cancellationToken: token );

        return true;
    }
}