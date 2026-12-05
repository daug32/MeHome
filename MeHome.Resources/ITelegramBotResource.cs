namespace MeHome.Resources;

/// <summary>Тексты Telegram-бота для указанной локали.</summary>
public interface ITelegramBotResource
{
    string Notes_UseButtons( string locale );
    string Notes_Title( string locale );
    string Notes_Empty( string locale );
    string Notes_Add( string locale );
    string Notes_Edit( string locale );
    string Notes_Delete( string locale );
    string Notes_Menu( string locale );
    string Notes_Back( string locale );
    string Notes_Enter( string locale );
    string Notes_EnterEdit( string locale );
    string Notes_ConfirmEdit( string locale );
    string Notes_AskDelete( string locale );
    string Notes_Cancel( string locale );
    string Notes_Unavailable( string locale );
    string Notes_Previous( string locale );
    string Notes_Next( string locale );
    /// <summary>Настройки бота</summary>
    string Settings_Title( string locale );
    /// <summary>Настройки</summary>
    string Settings_Menu( string locale );
    /// <summary>Уведомления покупок</summary>
    string Settings_ShoppingReminders( string locale );
    /// <summary>Назад к настройкам</summary>
    string Settings_Back( string locale );
    /// <summary>Напоминания о покупках выключены</summary>
    string Settings_Disabled( string locale );
    /// <summary>Напоминание о покупках в указанное время МСК</summary>
    string Settings_Enabled( string time, string locale );
    /// <summary>Указать время</summary>
    string Settings_Edit( string locale );
    /// <summary>Отключить уведомления</summary>
    string Settings_Disable( string locale );
    /// <summary>Введите московское время в формате ЧЧ:ММ, например 17:30.</summary>
    string Settings_Prompt( string locale );
    /// <summary>Нужно купить</summary>
    string Reminder_Title( string locale );

    string Batch_Added( string count, string name, string locale );
    string Unit_Piece( string locale );
    string Unit_Milliliter( string locale );
    string Unit_Gram( string locale );
    /// <summary>Сокращение единицы «упаковка» для записи количества.</summary>
    string Unit_Pack( string locale );
    string Unit_PieceLabel( string locale );
    string Unit_MilliliterLabel( string locale );
    string Unit_GramLabel( string locale );
    /// <summary>Название упаковок для кнопки выбора единицы.</summary>
    string Unit_PackLabel( string locale );
    string Unit_Edit( string locale );
    string Unit_Select( string locale );
    string Unit_Current( string value, string locale );
    string Unit_Actual( string value, string unit, string locale );
    string Unit_Required( string value, string locale );
    string Unit_Changed( string locale );
    string Batch_Buy( string locale );
    string Batch_EnterUsedCount( string locale );
    string Batch_NotFound( string locale );
    string Batch_PurchasedCountPrompt( string unit, string locale );
    string Batch_RemainingCountPrompt( string unit, string locale );
    /// <summary>Предлагает выбрать партию, для которой пользователь укажет остаток.</summary>
    string Batch_SelectForRemainingCount( string locale );
    string Batch_SelectUsed( string locale );
    string Batch_SetCount( string locale );
    string Batch_Total( string count, string requiredCount, string locale );
    string Batch_Use( string locale );
    string Batch_Used( string count, string name, string remainingCount, string locale );
    string Batch_UsedCountPrompt( string unit, string locale );
    string Common_Cancel( string locale );
    string Common_No( string locale );
    string Common_Yes( string locale );
    string Create_ActualCountExpected( string locale );
    string Create_Completed( string name, string locale );
    string Create_ConfirmDetails( string? name, int expirationDays, string actualCount, string requiredCount, string group, string locale );
    string Create_ConfirmPrompt( string locale );
    string Create_EnterActualCount( string unit, string locale );
    string Create_EnterExpirationDays( string locale );
    string Create_EnterName( string locale );
    string Create_EnterRequiredCount( string locale );
    string Create_ExpirationDaysExpected( string locale );
    string Create_InvalidActualCount( string locale );
    string Create_InvalidExpirationDays( string locale );
    string Create_InvalidRequiredCount( string locale );
    string Create_NameAlreadyRegistered( string locale );
    string Create_NameExpected( string locale );
    string Create_RequiredCountExpected( string locale );
    string Create_SelectGroup( string locale );
    string Draft_NotFound( string locale );
    string Edit_EnterExpirationDays( string locale );
    string Edit_EnterName( string locale );
    string Edit_EnterRequiredCount( string locale );
    string Edit_ExpirationDays( string locale );
    string Edit_ExpirationDaysChanged( string locale );
    string Edit_Group( string locale );
    string Edit_GroupChanged( string locale );
    string Edit_InvalidExpirationDays( string locale );
    string Edit_InvalidRequiredCount( string locale );
    string Edit_Name( string locale );
    string Edit_NameAlreadyExists( string locale );
    string Edit_NameChanged( string locale );
    string Edit_NameExpected( string locale );
    string Edit_RequiredCount( string locale );
    string Edit_RequiredCountChanged( string locale );
    string Edit_SelectField( string card, string locale );
    string Group_BakedGoods( string locale );
    string Group_ButterBread( string locale );
    string Group_CannedGoods( string locale );
    string Group_Fruits( string locale );
    string Group_GroatsAndPasta( string locale );
    string Group_Meat( string locale );
    string Group_MilkBased( string locale );
    string Group_Other( string locale );
    string Group_Pets( string locale );
    string Group_Sauces( string locale );
    string Group_SelfCooked( string locale );
    string Group_Spices( string locale );
    string Group_Sweets( string locale );
    string Group_TeaAndCoffee( string locale );
    string Group_Vegetables( string locale );
    string Help_Commands( string commands, string locale );
    string Help_Description( string locale );
    string Help_UnknownCommand( string command, string locale );
    string Menu_Back( string locale );
    string Menu_BackToMenu( string locale );
    string Menu_Description( string locale );
    string Menu_Title( string locale );
    string Missing_List( string products, string locale );
    string Missing_None( string locale );
    string Missing_Product( string name, string missingCount, string actualCount, string requiredCount, string locale );
    string Missing_Show( string locale );
    string Operation_Cancelled( string locale );
    string Product_BackToGroup( string group, string locale );
    string Product_Card( string name, int expirationDays, string actualCount, string requiredCount, string group, string locale );
    string Product_Edit( string locale );
    string Product_NotFound( string locale );
    string Product_Remove( string locale );
    string Product_SelectGroup( string? name, string locale );
    string Products_Search( string locale );
    string Products_SearchPrompt( string locale );
    string Products_SearchEmpty( string locale );
    string Products_SearchResults( string locale );
    string Products_Add( string locale );
    string Products_Back( string locale );
    string Products_BackToList( string locale );
    string Products_ListItem( string name, string actualCount, string requiredCount, string locale );
    string Products_Title( string locale );
    string Products_View( string locale );
    string Registration_AnotherUser( string locale );
    string Registration_Completed( string username, string locale );
    string Remove_AlreadyDeleted( string locale );
    string Remove_Completed( string name, string locale );
    string Remove_Confirm( string name, string locale );
    string Validation_InvalidCount( string locale );
    string Validation_NotNumber( string locale );
}
