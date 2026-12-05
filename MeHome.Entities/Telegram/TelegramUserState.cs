namespace MeHome.Entities;

// ReSharper disable InconsistentNaming
public enum TelegramUserState
{
    Free = 1,
    NoteCreationText = 16,
    NoteEditText = 17,
    NoteEditConfirmation = 18,
    NoteDeleteConfirmation = 19,
    WaitingShoppingReminderTime = 15,
    WaitingProductSearchQuery = 20,

    CreateProduct_WaitingProductName = 2,
    CreateProduct_WaitingProductExpirationDays = 3,
    CreateProduct_WaitingProductRequiredCount = 4,
    CreateProduct_WaitingConfirmation = 5,
    CreateProduct_WaitingProductActualCount = 11,
    CreateProduct_WaitingUnit = 13,

    UpdateProduct_WaitingProductName = 6,
    UpdateProduct_WaitingProductExpirationDays = 7,
    UpdateProduct_WaitingProductRequiredCount = 8,
    UpdateProduct_WaitingUnitCounts = 14,

    ProductBatch_WaitingAdditionCount = 9,
    ProductBatch_WaitingRemovingCount = 10,
    ProductBatch_WaitingSettingCount = 12,
}
