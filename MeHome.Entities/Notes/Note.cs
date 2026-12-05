namespace MeHome.Entities.Notes;

/// <summary>Личная текстовая заметка пользователя.</summary>
public sealed class Note
{
    public long Id { get; private set; }
    public long UserId { get; private set; }
    public string Text { get; private set; } = null!;
    public DateTime CreationDateUtc { get; private set; }

    private Note() {}

    public Note( long userId, string text )
    {
        UserId = userId;
        CreationDateUtc = DateTime.UtcNow;
        ChangeText( text );
    }

    /// <summary>Заменяет текст, сохраняя исходное форматирование.</summary>
    public void ChangeText( string text )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace( text );
        Text = text;
    }
}
