namespace MeHome.Entities.Drafts;

public class Draft
{
    public long Id { get; private set; }
    public long UserId { get; private set; }
    public DateTime CreationDateUtc { get; private set; }
    public DateTime UpdateDateUtc { get; private set; }
    public DraftType Type { get; private set; }
    public string? JsonValue { get; private set; }
    public bool IsCompleted { get; private set; }

    // Private ctor for EF
    private Draft() {}

    public Draft( long userId, DraftType draftType )
    {
        UserId = userId;
        CreationDateUtc = DateTime.UtcNow;
        UpdateDateUtc = DateTime.UtcNow;
        Type = draftType;
        JsonValue = null;
        IsCompleted = false;
    }

    public void Update( UpdateDraftCommand command )
    {
        JsonValue = command.NewJsonValue;
        UpdateDateUtc = DateTime.UtcNow;
    }

    public void Update( CompleteDraftCommand _ )
    {
        if ( Type is DraftType.EditNote or DraftType.DeleteNote )
        {
            JsonValue = null;
        }
        IsCompleted = true;
        UpdateDateUtc = DateTime.UtcNow;
    }
}
