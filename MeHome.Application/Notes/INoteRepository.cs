using MeHome.Entities.Notes;

namespace MeHome.Application.Notes;

/// <summary>Доступ к заметкам в пределах владельца.</summary>
public interface INoteRepository
{
    /// <summary>Читает страницу от новых заметок к старым.</summary>
    Task<List<Note>> ListAsync( long userId, int offset, int count, CancellationToken token );

    /// <summary>Ищет заметку владельца.</summary>
    Task<Note?> FindAsync( long userId, long noteId, CancellationToken token );

    /// <summary>Добавляет заметку.</summary>
    Task AddAsync( Note note, CancellationToken token );

    /// <summary>Удаляет загруженную заметку.</summary>
    void Remove( Note note );
}
