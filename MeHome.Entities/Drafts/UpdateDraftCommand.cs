namespace MeHome.Entities.Drafts;

public class UpdateDraftCommand
{
    public string NewJsonValue { get; }

    public UpdateDraftCommand( string newJsonValue )
    {
        NewJsonValue = String.IsNullOrWhiteSpace( newJsonValue ) ? throw new ArgumentException( "NewJsonValue was not provided" ) : newJsonValue.Trim();
    }
}
