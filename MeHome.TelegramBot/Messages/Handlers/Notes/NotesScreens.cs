using System.Globalization;
using MeHome.Application.Notes;
using MeHome.Entities.Notes;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands;

namespace MeHome.TelegramBot.Messages.Handlers.Notes;

internal sealed class NotesScreens
{
    private const int PageSize = 10;
    private readonly INoteRepository _notes;

    public NotesScreens( INoteRepository notes )
    {
        _notes = notes;
    }

    public async Task ListAsync( TelegramContext ctx, int page, CancellationToken token )
    {
        List<Note> notes = await _notes.ListAsync( ctx.UserModel!.User.Id, checked( page * PageSize ), PageSize + 1, token );
        if ( page > 0 && notes.Count == 0 )
        {
            await ListAsync( ctx, 0, token );
            return;
        }

        string locale = ctx.Locale;
        await ctx.SendMessage( notes.Count == 0 ? ctx.Resources.Notes_Empty( locale ) : ctx.Resources.Notes_Title( locale ),
            keyboard =>
            {
                foreach ( Note note in notes.Take( PageSize ) )
                {
                    Button( keyboard, Label( note.Text ), NoteAction.Open, note.Id );
                }

                if ( page > 0 )
                {
                    Button( keyboard, ctx.Resources.Notes_Previous( locale ), NoteAction.Page, page - 1 );
                }
                if ( notes.Count > PageSize )
                {
                    Button( keyboard, ctx.Resources.Notes_Next( locale ), NoteAction.Page, page + 1 );
                }

                Button( keyboard, ctx.Resources.Notes_Add( locale ), NoteAction.Add );
                return keyboard.AddNewRow().AddButton<MenuButtonHandler>( ctx.Resources.Notes_Menu( locale ) );
            }, token );
    }

    public static Task CardAsync( TelegramContext ctx, Note note, CancellationToken token )
    {
        return ctx.SendMessage( note.Text, keyboard =>
        {
            Button( keyboard, ctx.Resources.Notes_Edit( ctx.Locale ), NoteAction.Edit, note.Id );
            Button( keyboard, ctx.Resources.Notes_Delete( ctx.Locale ), NoteAction.Delete, note.Id );
            keyboard.AddNewRow().AddButton<MenuButtonHandler>( ctx.Resources.Notes_Menu( ctx.Locale ) );
            return BackToList( ctx, keyboard );
        }, token );
    }

    public static Task UnavailableAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage( ctx.Resources.Notes_Unavailable( ctx.Locale ), k => BackToList( ctx, k ), token );
    }

    public static Task EnterAsync( TelegramContext ctx, long? editDraftId, CancellationToken token )
    {
        return ctx.SendMessage( editDraftId.HasValue ? ctx.Resources.Notes_EnterEdit( ctx.Locale ) : ctx.Resources.Notes_Enter( ctx.Locale ),
            keyboard => editDraftId.HasValue
                ? Button( keyboard, ctx.Resources.Notes_Cancel( ctx.Locale ), NoteAction.Cancel, editDraftId.Value )
                : BackToList( ctx, keyboard ), token );
    }

    public static Task ConfirmAsync( TelegramContext ctx, long draftId, string? proposedText, CancellationToken token )
    {
        return ctx.SendMessage( proposedText ?? ctx.Resources.Notes_AskDelete( ctx.Locale ), keyboard =>
        {
            string label = proposedText is null ? ctx.Resources.Notes_Delete( ctx.Locale ) : ctx.Resources.Notes_ConfirmEdit( ctx.Locale );
            Button( keyboard, label, NoteAction.Confirm, draftId );
            return Button( keyboard, ctx.Resources.Notes_Cancel( ctx.Locale ), NoteAction.Cancel, draftId );
        }, token );
    }

    private static IKeyboardBuilderFactory.IBuilder Button( IKeyboardBuilderFactory.IBuilder keyboard, string label, NoteAction action, long id = 0 )
    {
        return keyboard.AddNewRow().AddButton<NoteButtonHandler, NoteButtonData>( label, new NoteButtonData { Action = action, Id = id } );
    }

    private static IKeyboardBuilderFactory.IBuilder BackToList( TelegramContext ctx, IKeyboardBuilderFactory.IBuilder keyboard )
    {
        return keyboard.AddNewRow().AddButton<ListNotesButtonHandler>( ctx.Resources.Notes_Back( ctx.Locale ) );
    }

    private static string Label( string text )
    {
        string line = "📝 " + String.Join( " ", text.Split( (char[]?)null, StringSplitOptions.RemoveEmptyEntries ) );
        StringInfo info = new( line );
        return info.LengthInTextElements > 48 ? info.SubstringByTextElements( 0, 47 ) + "…" : line;
    }
}
