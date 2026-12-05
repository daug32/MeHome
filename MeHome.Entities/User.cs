namespace MeHome.Entities;

public class User
{
    public long Id { get; set; }

    public string Username { get; set; }

    // private ctor for EF
    private User() {}

    public User( string username )
    {
        Username = String.IsNullOrWhiteSpace( username ) ? throw new ArgumentException( nameof( username ) ) : username;
    }
}
