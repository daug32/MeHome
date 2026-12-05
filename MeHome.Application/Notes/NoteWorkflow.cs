using System.Text.Json;
using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Notes;

namespace MeHome.Application.Notes;

/// <summary>Управляет сохранением личной заметки и подтверждением действий владельца.</summary>
public sealed class NoteWorkflow
{
    private readonly INoteRepository _notes;
    private readonly IDraftRepository _drafts;
    private readonly IUnitOfWork _unitOfWork;

    public NoteWorkflow( INoteRepository notes, IDraftRepository drafts, IUnitOfWork unitOfWork )
    {
        _notes = notes;
        _drafts = drafts;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Переводит пользователя в режим ввода новой заметки.</summary>
    public Task BeginCreationAsync( TelegramUser user, CancellationToken token )
    {
        user.State = TelegramUserState.NoteCreationText;
        return _unitOfWork.SaveChangesAsync( token );
    }

    /// <summary>Сохраняет введённую заметку и завершает ввод.</summary>
    public async Task<Note> CreateAsync( TelegramUser user, string text, CancellationToken token )
    {
        if ( user.State != TelegramUserState.NoteCreationText )
        {
            throw new InvalidOperationException( "Note creation is not active." );
        }

        Note note = new( user.UserId, text );
        await _notes.AddAsync( note, token );
        user.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        return note;
    }

    /// <summary>Начинает изменение или удаление существующей заметки владельца.</summary>
    public async Task<Draft?> BeginChangeAsync( TelegramUser user, long noteId, DraftType type, CancellationToken token )
    {
        TelegramUserState state = type switch
        {
            DraftType.EditNote => TelegramUserState.NoteEditText,
            DraftType.DeleteNote => TelegramUserState.NoteDeleteConfirmation,
            _ => throw new ArgumentOutOfRangeException( nameof( type ) )
        };
        if ( await _notes.FindAsync( user.UserId, noteId, token ) is null )
        {
            return null;
        }

        Draft draft = new( user.UserId, type );
        WriteDraft( draft, noteId, null );
        await _drafts.AddAsync( draft, token );
        user.State = state;
        await _unitOfWork.SaveChangesAsync( token );
        return draft;
    }

    /// <summary>Сохраняет предложенный текст до подтверждения.</summary>
    public async Task<Draft?> ProposeAsync( TelegramUser user, string text, CancellationToken token )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace( text );
        if ( user.State != TelegramUserState.NoteEditText )
        {
            return null;
        }

        Draft? draft = await _drafts.FirstOrDefaultActiveAsync( user.UserId, DraftType.EditNote, token );
        if ( draft is null )
        {
            return null;
        }

        WriteDraft( draft, ReadDraft( draft ).NoteId, text );
        user.State = TelegramUserState.NoteEditConfirmation;
        await _unitOfWork.SaveChangesAsync( token );
        return draft;
    }

    /// <summary>Завершает конкретную операцию. Возвращает карточку, если заметка доступна.</summary>
    public async Task<NoteChangeResult> FinishAsync( TelegramUser user, long draftId, bool confirm, CancellationToken token )
    {
        DraftType? type = user.State switch
        {
            TelegramUserState.NoteEditConfirmation => DraftType.EditNote,
            TelegramUserState.NoteEditText when !confirm => DraftType.EditNote,
            TelegramUserState.NoteDeleteConfirmation => DraftType.DeleteNote,
            _ => null
        };
        if ( type is null )
        {
            return new NoteChangeResult();
        }

        Draft? draft = await _drafts.FirstOrDefaultActiveAsync( user.UserId, type.Value, token );
        if ( draft is null || draft.Id != draftId )
        {
            return new NoteChangeResult();
        }

        NoteDraftData data = ReadDraft( draft );
        Note? note = await _notes.FindAsync( user.UserId, data.NoteId, token );
        bool deleted = false;
        if ( confirm && note is not null )
        {
            if ( type == DraftType.EditNote )
            {
                note.ChangeText( data.Text! );
            }
            else
            {
                _notes.Remove( note );
                deleted = true;
            }
        }

        draft.Update( new CompleteDraftCommand() );
        user.State = TelegramUserState.Free;
        await _unitOfWork.SaveChangesAsync( token );
        return new NoteChangeResult { Note = deleted ? null : note, Deleted = deleted };
    }

    private static NoteDraftData ReadDraft( Draft draft )
    {
        return JsonSerializer.Deserialize<NoteDraftData>( draft.JsonValue! )
            ?? throw new InvalidOperationException( "Missing note draft data." );
    }

    private static void WriteDraft( Draft draft, long noteId, string? text )
    {
        NoteDraftData data = new() { NoteId = noteId, Text = text };
        draft.Update( new UpdateDraftCommand( JsonSerializer.Serialize( data ) ) );
    }

    private sealed class NoteDraftData
    {
        public long NoteId { get; set; }
        public string? Text { get; set; }
    }
}

/// <summary>Результат завершения операции над заметкой.</summary>
public sealed class NoteChangeResult
{
    public Note? Note { get; init; }
    public bool Deleted { get; init; }
}
