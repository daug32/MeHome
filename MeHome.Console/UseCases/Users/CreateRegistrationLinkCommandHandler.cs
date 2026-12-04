using Common.Configuration.Configurations;
using MeHome.Application.DataAccess;
using MeHome.Application.Telegram;
using MeHome.Entities;

namespace MeHome.Console.UseCases.Users;

public class CreateRegistrationLinkCommandHandler
{
    private readonly ITelegramUserRepository _telegramUserRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TelegramConfiguration _telegramConfiguration;

    public CreateRegistrationLinkCommandHandler( ITelegramUserRepository telegramUserRepository, IUnitOfWork unitOfWork, TelegramConfiguration telegramConfiguration )
    {
        _telegramUserRepository = telegramUserRepository;
        _unitOfWork = unitOfWork;
        _telegramConfiguration = telegramConfiguration;
    }

    public async Task HandleAsync( CancellationToken token )
    {
        System.Console.Write( "UserId: " );
        string? strUserId = System.Console.ReadLine()?.Trim();
        if ( String.IsNullOrWhiteSpace( strUserId ) || !Int64.TryParse( strUserId, out long userId ) )
        {
            System.Console.WriteLine( "Invalid userId" );
            return;
        }

        TelegramUser? tgUser = await _telegramUserRepository.FirstOrDefaultAsync( x => x.UserId == userId, token );
        if ( tgUser is null )
        {
            System.Console.WriteLine( "User was not found" );
            return;
        }
        
        tgUser.Update( new CreateTelegramRegistrationLinkCommand() );
        await _unitOfWork.SaveChangesAsync( token );

        string? link = tgUser.BuildTelegramLink( _telegramConfiguration.BotUsername );
        if ( String.IsNullOrWhiteSpace( link ) )
        {
            System.Console.WriteLine( "Failed to create Telegram registration link. Probably, telegram configuration is not specified" );
            return;
        }

        System.Console.WriteLine( $"Registration link: {link}" );
    }
}