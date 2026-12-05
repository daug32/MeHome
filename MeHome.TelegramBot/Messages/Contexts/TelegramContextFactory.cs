using MeHome.Application.Telegram;
using MeHome.Application.Users;
using MeHome.Application.Users.Services;
using MeHome.Entities;
using MeHome.TelegramBot.Messages.Extensions;
using Telegram.Bot.Types;

namespace MeHome.TelegramBot.Messages.Contexts;

public interface ITelegramContextFactory
{
    Task<TelegramContext> CreateAsync( Update updateDto, CancellationToken token );
}

public class TelegramContextFactory : ITelegramContextFactory
{
    private readonly ITelegramUserRepository _telegramUserRepository;
    private readonly IUserModelLoaderService _userModelLoaderService;
    private readonly IServiceProvider _serviceProvider;

    public TelegramContextFactory( IUserModelLoaderService userModelLoaderService, IServiceProvider serviceProvider, ITelegramUserRepository telegramUserRepository )
    {
        _userModelLoaderService = userModelLoaderService;
        _serviceProvider = serviceProvider;
        _telegramUserRepository = telegramUserRepository;
    }

    public async Task<TelegramContext> CreateAsync( Update updateDto, CancellationToken token )
    {
        TelegramUser? tgUser = await _telegramUserRepository.SingleOrDefaultAsync(
            x => x.TelegramId == updateDto.GetChatId(),
            token );
        if ( tgUser is null )
        {
            return NeedAuth( updateDto );
        }

        // Пользователь хочет авторизоваться заново
        string? msg = updateDto.Message?.Text;
        if ( !String.IsNullOrWhiteSpace( msg ) && msg.StartsWith( "/start " ) )
        {
            return NeedAuth( updateDto );
        }

        UserModel? userModel = await _userModelLoaderService.LoadAsync( tgUser.UserId, token );
        return new TelegramContext(
            userModel,
            updateDto,
            _serviceProvider );
    }

    private TelegramContext NeedAuth( Update updateDto )
    {
        return new TelegramContext( null, updateDto, _serviceProvider )
        {
            NeedAuthentication = true
        };
    }
}
