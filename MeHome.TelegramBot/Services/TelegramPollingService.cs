using Common.Configuration.Configurations;
using MeHome.TelegramBot.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

namespace MeHome.TelegramBot.Services;

public class TelegramPollingService : BackgroundService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly TelegramConfiguration _configuration;
    private readonly TelegramPollingOptions _pollingOptions;
    private readonly ILogger<TelegramPollingService> _logger;

    public TelegramPollingService(
        ITelegramBotClient botClient,
        IServiceScopeFactory serviceScopeFactory,
        TelegramConfiguration configuration,
        TelegramPollingOptions pollingOptions,
        ILogger<TelegramPollingService> logger )
    {
        _botClient = botClient;
        _serviceScopeFactory = serviceScopeFactory;
        _configuration = configuration;
        _pollingOptions = pollingOptions;
        _logger = logger;
    }

    protected override async Task ExecuteAsync( CancellationToken stoppingToken )
    {
        _logger.LogInformation(
            "Telegram polling started with a {PollingTimeoutSeconds}s long polling timeout",
            _configuration.PollingTimeoutSeconds );

        int? offset = null;
        bool dropPendingUpdates = _configuration.DropPendingUpdates;

        while ( !stoppingToken.IsCancellationRequested )
        {
            try
            {
                if ( dropPendingUpdates )
                {
                    offset = await DropPendingUpdatesAsync( stoppingToken );
                    dropPendingUpdates = false;
                }

                Update[] updates = await _botClient.GetUpdates(
                    offset: offset,
                    limit: null,
                    timeout: _configuration.PollingTimeoutSeconds,
                    allowedUpdates: _pollingOptions.AllowedUpdates,
                    cancellationToken: stoppingToken );

                foreach ( Update update in updates )
                {
                    await HandleUpdateSafelyAsync( update, stoppingToken );
                    offset = update.Id + 1;
                }
            }
            catch ( OperationCanceledException ) when ( stoppingToken.IsCancellationRequested )
            {
                break;
            }
            catch ( ApiRequestException exception )
            {
                _logger.LogError(
                    exception,
                    "Telegram Bot API returned error {ErrorCode}: {ErrorMessage}",
                    exception.ErrorCode,
                    exception.Message );

                await DelayAsync( GetApiErrorDelay( exception ), stoppingToken );
            }
            catch ( RequestException exception )
            {
                _logger.LogError( exception, "Telegram Bot API request failed" );
                await DelayAsync( _pollingOptions.ErrorDelay, stoppingToken );
            }
            catch ( Exception exception )
            {
                _logger.LogError( exception, "Unexpected error while polling Telegram updates" );
                await DelayAsync( _pollingOptions.ErrorDelay, stoppingToken );
            }
        }

        _logger.LogInformation( "Telegram polling stopped" );
    }

    private async Task HandleUpdateSafelyAsync( Update update, CancellationToken cancellationToken )
    {
        try
        {
            await HandleUpdateAsync( update, cancellationToken );
        }
        catch ( OperationCanceledException ) when ( cancellationToken.IsCancellationRequested )
        {
            throw;
        }
        catch ( Exception exception )
        {
            // A single failing update must not stop the polling loop and must not be
            // redelivered forever, so the error is logged and the offset still advances.
            _logger.LogError( exception, "Failed to handle Telegram update {UpdateId}", update.Id );
        }
    }

    private async Task HandleUpdateAsync( Update update, CancellationToken cancellationToken )
    {
        using IServiceScope scope = _serviceScopeFactory.CreateScope();
        ITelegramUpdateHandler updateHandler = scope.ServiceProvider.GetRequiredService<ITelegramUpdateHandler>();

        await updateHandler.HandleAsync( update, cancellationToken );
    }

    private async Task<int?> DropPendingUpdatesAsync( CancellationToken cancellationToken )
    {
        Update[] updates = await _botClient.GetUpdates(
            offset: -1,
            limit: 1,
            timeout: 0,
            allowedUpdates: null,
            cancellationToken: cancellationToken );

        if ( updates.Length == 0 )
        {
            return null;
        }

        int offset = updates[ ^1 ].Id + 1;

        _logger.LogInformation( "Pending Telegram updates dropped, starting from offset {Offset}", offset );

        return offset;
    }

    private TimeSpan GetApiErrorDelay( ApiRequestException exception )
    {
        int? retryAfterSeconds = exception.Parameters?.RetryAfter;

        return retryAfterSeconds.HasValue
            ? TimeSpan.FromSeconds( retryAfterSeconds.Value )
            : _pollingOptions.RateLimitFallbackDelay;
    }

    private static async Task DelayAsync( TimeSpan delay, CancellationToken cancellationToken )
    {
        try
        {
            await Task.Delay( delay, cancellationToken );
        }
        catch ( OperationCanceledException )
        {
            // Shutdown requested; the polling loop exits on the next iteration.
        }
    }
}
