using System.Globalization;
using System.Resources;

namespace MeHome.Resources;

// ReSharper disable ArrangeMethodOrOperatorBody
internal sealed class TelegramBotResource : ITelegramBotResource
{
    private static readonly ResourceManager _messages = new( "MeHome.Resources.I18n.BotMessages", typeof( TelegramBotResource ).Assembly );

    private static string Translate( string key, string locale )
    {
        return _messages.GetString( key, CultureInfo.GetCultureInfo( locale ) )
            ?? throw new MissingManifestResourceException( $"Missing translation '{key}' for locale '{locale}'." );
    }

    public string Notes_Title( string locale ) => Translate( nameof( Notes_Title ), locale );
    public string Notes_Empty( string locale ) => Translate( nameof( Notes_Empty ), locale );
    public string Notes_Add( string locale ) => Translate( nameof( Notes_Add ), locale );
    public string Notes_Edit( string locale ) => Translate( nameof( Notes_Edit ), locale );
    public string Notes_Delete( string locale ) => Translate( nameof( Notes_Delete ), locale );
    public string Notes_Menu( string locale ) => Translate( nameof( Notes_Menu ), locale );
    public string Notes_Back( string locale ) => Translate( nameof( Notes_Back ), locale );
    public string Notes_Enter( string locale ) => Translate( nameof( Notes_Enter ), locale );
    public string Notes_EnterEdit( string locale ) => Translate( nameof( Notes_EnterEdit ), locale );
    public string Notes_ConfirmEdit( string locale ) => Translate( nameof( Notes_ConfirmEdit ), locale );
    public string Notes_AskDelete( string locale ) => Translate( nameof( Notes_AskDelete ), locale );
    public string Notes_Cancel( string locale ) => Translate( nameof( Notes_Cancel ), locale );
    public string Notes_Unavailable( string locale ) => Translate( nameof( Notes_Unavailable ), locale );
    public string Notes_Previous( string locale ) => Translate( nameof( Notes_Previous ), locale );
    public string Notes_Next( string locale ) => Translate( nameof( Notes_Next ), locale );

    public string Notes_UseButtons( string locale ) => Translate( nameof( Notes_UseButtons ), locale );

    public string Settings_Title( string locale )
    {
        return Translate( nameof( Settings_Title ), locale );
    }

    public string Settings_Menu( string locale )
    {
        return Translate( nameof( Settings_Menu ), locale );
    }

    public string Settings_ShoppingReminders( string locale )
    {
        return Translate( nameof( Settings_ShoppingReminders ), locale );
    }

    public string Settings_Back( string locale )
    {
        return Translate( nameof( Settings_Back ), locale );
    }

    public string Settings_Disabled( string locale )
    {
        return Translate( nameof( Settings_Disabled ), locale );
    }

    public string Settings_Enabled( string time, string locale )
    {
        return String.Format( Translate( nameof( Settings_Enabled ), locale ), time );
    }

    public string Settings_Edit( string locale )
    {
        return Translate( nameof( Settings_Edit ), locale );
    }

    public string Settings_Disable( string locale )
    {
        return Translate( nameof( Settings_Disable ), locale );
    }

    public string Settings_Prompt( string locale )
    {
        return Translate( nameof( Settings_Prompt ), locale );
    }

    public string Reminder_Title( string locale )
    {
        return Translate( nameof( Reminder_Title ), locale );
    }

    public string Batch_Added( string count, string name, string locale )
    {
        return String.Format( Translate( nameof( Batch_Added ), locale ), count, name );
    }

    public string Unit_Piece( string locale )
    {
        return Translate( nameof( Unit_Piece ), locale );
    }

    public string Unit_Milliliter( string locale )
    {
        return Translate( nameof( Unit_Milliliter ), locale );
    }

    public string Unit_Gram( string locale )
    {
        return Translate( nameof( Unit_Gram ), locale );
    }

    public string Unit_Pack( string locale )
    {
        return Translate( nameof( Unit_Pack ), locale );
    }

    public string Unit_PieceLabel( string locale )
    {
        return Translate( nameof( Unit_PieceLabel ), locale );
    }

    public string Unit_MilliliterLabel( string locale )
    {
        return Translate( nameof( Unit_MilliliterLabel ), locale );
    }

    public string Unit_GramLabel( string locale )
    {
        return Translate( nameof( Unit_GramLabel ), locale );
    }

    public string Unit_PackLabel( string locale )
    {
        return Translate( nameof( Unit_PackLabel ), locale );
    }

    public string Unit_Edit( string locale )
    {
        return Translate( nameof( Unit_Edit ), locale );
    }

    public string Unit_Select( string locale )
    {
        return Translate( nameof( Unit_Select ), locale );
    }

    public string Unit_Current( string value, string locale )
    {
        return String.Format( Translate( nameof( Unit_Current ), locale ), value );
    }

    public string Unit_Actual( string value, string unit, string locale )
    {
        return String.Format( Translate( nameof( Unit_Actual ), locale ), value, unit );
    }

    public string Unit_Required( string value, string locale )
    {
        return String.Format( Translate( nameof( Unit_Required ), locale ), value );
    }

    public string Unit_Changed( string locale )
    {
        return Translate( nameof( Unit_Changed ), locale );
    }

    public string Batch_Buy( string locale )
    {
        return Translate( nameof( Batch_Buy ), locale );
    }

    public string Batch_EnterUsedCount( string locale )
    {
        return Translate( nameof( Batch_EnterUsedCount ), locale );
    }

    public string Batch_NotFound( string locale )
    {
        return Translate( nameof( Batch_NotFound ), locale );
    }

    public string Batch_PurchasedCountPrompt( string unit, string locale )
    {
        return String.Format( Translate( nameof( Batch_PurchasedCountPrompt ), locale ), unit );
    }

    public string Batch_RemainingCountPrompt( string unit, string locale )
    {
        return String.Format( Translate( nameof( Batch_RemainingCountPrompt ), locale ), unit );
    }

    public string Batch_SelectForRemainingCount( string locale )
    {
        return Translate( nameof( Batch_SelectForRemainingCount ), locale );
    }

    public string Batch_SelectUsed( string locale )
    {
        return Translate( nameof( Batch_SelectUsed ), locale );
    }

    public string Batch_SetCount( string locale )
    {
        return Translate( nameof( Batch_SetCount ), locale );
    }

    public string Batch_Total( string count, string requiredCount, string locale )
    {
        return String.Format( Translate( nameof( Batch_Total ), locale ), count, requiredCount );
    }

    public string Batch_Use( string locale )
    {
        return Translate( nameof( Batch_Use ), locale );
    }

    public string Batch_Used( string count, string name, string remainingCount, string locale )
    {
        return String.Format( Translate( nameof( Batch_Used ), locale ), count, name, remainingCount );
    }

    public string Batch_UsedCountPrompt( string unit, string locale )
    {
        return String.Format( Translate( nameof( Batch_UsedCountPrompt ), locale ), unit );
    }

    public string Common_Cancel( string locale )
    {
        return Translate( nameof( Common_Cancel ), locale );
    }

    public string Common_No( string locale )
    {
        return Translate( nameof( Common_No ), locale );
    }

    public string Common_Yes( string locale )
    {
        return Translate( nameof( Common_Yes ), locale );
    }

    public string Create_ActualCountExpected( string locale )
    {
        return Translate( nameof( Create_ActualCountExpected ), locale );
    }

    public string Create_Completed( string name, string locale )
    {
        return String.Format( Translate( nameof( Create_Completed ), locale ), name );
    }

    public string Create_ConfirmDetails( string? name, int expirationDays, string actualCount, string requiredCount, string group, string locale )
    {
        return String.Format( Translate( nameof( Create_ConfirmDetails ), locale ), name, expirationDays, actualCount, requiredCount, group );
    }

    public string Create_ConfirmPrompt( string locale )
    {
        return Translate( nameof( Create_ConfirmPrompt ), locale );
    }

    public string Create_EnterActualCount( string unit, string locale )
    {
        return String.Format( Translate( nameof( Create_EnterActualCount ), locale ), unit );
    }

    public string Create_EnterExpirationDays( string locale )
    {
        return Translate( nameof( Create_EnterExpirationDays ), locale );
    }

    public string Create_EnterName( string locale )
    {
        return Translate( nameof( Create_EnterName ), locale );
    }

    public string Create_EnterRequiredCount( string locale )
    {
        return Translate( nameof( Create_EnterRequiredCount ), locale );
    }

    public string Create_ExpirationDaysExpected( string locale )
    {
        return Translate( nameof( Create_ExpirationDaysExpected ), locale );
    }

    public string Create_InvalidActualCount( string locale )
    {
        return Translate( nameof( Create_InvalidActualCount ), locale );
    }

    public string Create_InvalidExpirationDays( string locale )
    {
        return Translate( nameof( Create_InvalidExpirationDays ), locale );
    }

    public string Create_InvalidRequiredCount( string locale )
    {
        return Translate( nameof( Create_InvalidRequiredCount ), locale );
    }

    public string Create_NameAlreadyRegistered( string locale )
    {
        return Translate( nameof( Create_NameAlreadyRegistered ), locale );
    }

    public string Create_NameExpected( string locale )
    {
        return Translate( nameof( Create_NameExpected ), locale );
    }

    public string Create_RequiredCountExpected( string locale )
    {
        return Translate( nameof( Create_RequiredCountExpected ), locale );
    }

    public string Create_SelectGroup( string locale )
    {
        return Translate( nameof( Create_SelectGroup ), locale );
    }

    public string Draft_NotFound( string locale )
    {
        return Translate( nameof( Draft_NotFound ), locale );
    }

    public string Edit_EnterExpirationDays( string locale )
    {
        return Translate( nameof( Edit_EnterExpirationDays ), locale );
    }

    public string Edit_EnterName( string locale )
    {
        return Translate( nameof( Edit_EnterName ), locale );
    }

    public string Edit_EnterRequiredCount( string locale )
    {
        return Translate( nameof( Edit_EnterRequiredCount ), locale );
    }

    public string Edit_ExpirationDays( string locale )
    {
        return Translate( nameof( Edit_ExpirationDays ), locale );
    }

    public string Edit_ExpirationDaysChanged( string locale )
    {
        return Translate( nameof( Edit_ExpirationDaysChanged ), locale );
    }

    public string Edit_Group( string locale )
    {
        return Translate( nameof( Edit_Group ), locale );
    }

    public string Edit_GroupChanged( string locale )
    {
        return Translate( nameof( Edit_GroupChanged ), locale );
    }

    public string Edit_InvalidExpirationDays( string locale )
    {
        return Translate( nameof( Edit_InvalidExpirationDays ), locale );
    }

    public string Edit_InvalidRequiredCount( string locale )
    {
        return Translate( nameof( Edit_InvalidRequiredCount ), locale );
    }

    public string Edit_Name( string locale )
    {
        return Translate( nameof( Edit_Name ), locale );
    }

    public string Edit_NameAlreadyExists( string locale )
    {
        return Translate( nameof( Edit_NameAlreadyExists ), locale );
    }

    public string Edit_NameChanged( string locale )
    {
        return Translate( nameof( Edit_NameChanged ), locale );
    }

    public string Edit_NameExpected( string locale )
    {
        return Translate( nameof( Edit_NameExpected ), locale );
    }

    public string Edit_RequiredCount( string locale )
    {
        return Translate( nameof( Edit_RequiredCount ), locale );
    }

    public string Edit_RequiredCountChanged( string locale )
    {
        return Translate( nameof( Edit_RequiredCountChanged ), locale );
    }

    public string Edit_SelectField( string card, string locale )
    {
        return String.Format( Translate( nameof( Edit_SelectField ), locale ), card );
    }

    public string Group_BakedGoods( string locale )
    {
        return Translate( nameof( Group_BakedGoods ), locale );
    }

    public string Group_ButterBread( string locale )
    {
        return Translate( nameof( Group_ButterBread ), locale );
    }

    public string Group_CannedGoods( string locale )
    {
        return Translate( nameof( Group_CannedGoods ), locale );
    }

    public string Group_Fruits( string locale )
    {
        return Translate( nameof( Group_Fruits ), locale );
    }

    public string Group_GroatsAndPasta( string locale )
    {
        return Translate( nameof( Group_GroatsAndPasta ), locale );
    }

    public string Group_Meat( string locale )
    {
        return Translate( nameof( Group_Meat ), locale );
    }

    public string Group_MilkBased( string locale )
    {
        return Translate( nameof( Group_MilkBased ), locale );
    }

    public string Group_Other( string locale )
    {
        return Translate( nameof( Group_Other ), locale );
    }

    public string Group_Pets( string locale )
    {
        return Translate( nameof( Group_Pets ), locale );
    }

    public string Group_Sauces( string locale )
    {
        return Translate( nameof( Group_Sauces ), locale );
    }

    public string Group_SelfCooked( string locale )
    {
        return Translate( nameof( Group_SelfCooked ), locale );
    }

    public string Group_Spices( string locale )
    {
        return Translate( nameof( Group_Spices ), locale );
    }

    public string Group_Sweets( string locale )
    {
        return Translate( nameof( Group_Sweets ), locale );
    }

    public string Group_TeaAndCoffee( string locale )
    {
        return Translate( nameof( Group_TeaAndCoffee ), locale );
    }

    public string Group_Vegetables( string locale )
    {
        return Translate( nameof( Group_Vegetables ), locale );
    }

    public string Help_Commands( string commands, string locale )
    {
        return String.Format( Translate( nameof( Help_Commands ), locale ), commands );
    }

    public string Help_Description( string locale )
    {
        return Translate( nameof( Help_Description ), locale );
    }

    public string Help_UnknownCommand( string command, string locale )
    {
        return String.Format( Translate( nameof( Help_UnknownCommand ), locale ), command );
    }

    public string Menu_Back( string locale )
    {
        return Translate( nameof( Menu_Back ), locale );
    }

    public string Menu_BackToMenu( string locale )
    {
        return Translate( nameof( Menu_BackToMenu ), locale );
    }

    public string Menu_Description( string locale )
    {
        return Translate( nameof( Menu_Description ), locale );
    }

    public string Menu_Title( string locale )
    {
        return Translate( nameof( Menu_Title ), locale );
    }

    public string Missing_List( string products, string locale )
    {
        return String.Format( Translate( nameof( Missing_List ), locale ), products );
    }

    public string Missing_None( string locale )
    {
        return Translate( nameof( Missing_None ), locale );
    }

    public string Missing_Product( string name, string missingCount, string actualCount, string requiredCount, string locale )
    {
        return String.Format( Translate( nameof( Missing_Product ), locale ), name, missingCount, actualCount, requiredCount );
    }

    public string Missing_Show( string locale )
    {
        return Translate( nameof( Missing_Show ), locale );
    }

    public string Operation_Cancelled( string locale )
    {
        return Translate( nameof( Operation_Cancelled ), locale );
    }

    public string Product_BackToGroup( string group, string locale )
    {
        return String.Format( Translate( nameof( Product_BackToGroup ), locale ), group );
    }

    public string Product_Card( string name, int expirationDays, string actualCount, string requiredCount, string group, string locale )
    {
        return String.Format( Translate( nameof( Product_Card ), locale ), name, expirationDays, actualCount, requiredCount, group );
    }

    public string Product_Edit( string locale )
    {
        return Translate( nameof( Product_Edit ), locale );
    }

    public string Product_NotFound( string locale )
    {
        return Translate( nameof( Product_NotFound ), locale );
    }

    public string Product_Remove( string locale )
    {
        return Translate( nameof( Product_Remove ), locale );
    }

    public string Product_SelectGroup( string? name, string locale )
    {
        return String.Format( Translate( nameof( Product_SelectGroup ), locale ), name );
    }

    public string Products_Search( string locale )
    {
        return Translate( nameof( Products_Search ), locale );
    }

    public string Products_SearchPrompt( string locale )
    {
        return Translate( nameof( Products_SearchPrompt ), locale );
    }

    public string Products_SearchEmpty( string locale )
    {
        return Translate( nameof( Products_SearchEmpty ), locale );
    }

    public string Products_SearchResults( string locale )
    {
        return Translate( nameof( Products_SearchResults ), locale );
    }

    public string Products_Add( string locale )
    {
        return Translate( nameof( Products_Add ), locale );
    }

    public string Products_Back( string locale )
    {
        return Translate( nameof( Products_Back ), locale );
    }

    public string Products_BackToList( string locale )
    {
        return Translate( nameof( Products_BackToList ), locale );
    }

    public string Products_ListItem( string name, string actualCount, string requiredCount, string locale )
    {
        return String.Format( Translate( nameof( Products_ListItem ), locale ), name, actualCount, requiredCount );
    }

    public string Products_Title( string locale )
    {
        return Translate( nameof( Products_Title ), locale );
    }

    public string Products_View( string locale )
    {
        return Translate( nameof( Products_View ), locale );
    }

    public string Registration_AnotherUser( string locale )
    {
        return Translate( nameof( Registration_AnotherUser ), locale );
    }

    public string Registration_Completed( string username, string locale )
    {
        return String.Format( Translate( nameof( Registration_Completed ), locale ), username );
    }

    public string Remove_AlreadyDeleted( string locale )
    {
        return Translate( nameof( Remove_AlreadyDeleted ), locale );
    }

    public string Remove_Completed( string name, string locale )
    {
        return String.Format( Translate( nameof( Remove_Completed ), locale ), name );
    }

    public string Remove_Confirm( string name, string locale )
    {
        return String.Format( Translate( nameof( Remove_Confirm ), locale ), name );
    }

    public string Validation_InvalidCount( string locale )
    {
        return Translate( nameof( Validation_InvalidCount ), locale );
    }

    public string Validation_NotNumber( string locale )
    {
        return Translate( nameof( Validation_NotNumber ), locale );
    }
}
