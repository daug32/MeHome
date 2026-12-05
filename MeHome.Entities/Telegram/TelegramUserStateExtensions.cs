namespace MeHome.Entities.Telegram;

public static class TelegramUserStateExtensions
{
    public static bool IsProductCreationState( this TelegramUserState state )
    {
        return state is TelegramUserState.CreateProduct_WaitingConfirmation
            or TelegramUserState.CreateProduct_WaitingUnit
            or TelegramUserState.CreateProduct_WaitingProductActualCount
            or TelegramUserState.CreateProduct_WaitingProductName
            or TelegramUserState.CreateProduct_WaitingProductExpirationDays
            or TelegramUserState.CreateProduct_WaitingProductRequiredCount;
    }
}
