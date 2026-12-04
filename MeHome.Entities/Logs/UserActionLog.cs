namespace MeHome.Entities;

public class UserActionLog
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string? Value { get; set; }
    public UserActionLogType ActionType { get; set; }
    public DateTime CreationDateUtc { get; set; }
    
    // Private ctor for EF
    private UserActionLog() {}

    public static UserActionLog Create( long userId, string value, UserActionLogType logType )
    {
        return new UserActionLog()
        {
            UserId = userId,
            ActionType = logType,
            CreationDateUtc = DateTime.UtcNow,
            Value = value,
        };
    }
}