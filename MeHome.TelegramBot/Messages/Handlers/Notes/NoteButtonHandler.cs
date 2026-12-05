using MeHome.Application.Notes;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Notes;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.MainCommands.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Notes;

internal enum NoteAction { Open, Page, Add, Edit, Delete, Confirm, Cancel }

internal sealed class NoteButtonData
{
    public NoteAction Action { get; init; }
    public long Id { get; init; }
}

internal sealed class ListNotesButtonHandler : ITelegramButtonHandler
{
    private readonly NotesScreens _screens;
    private readonly IOperationCancellationService _cancellation;

    public ListNotesButtonHandler( NotesScreens screens, IOperationCancellationService cancellation )
    {
        _screens = screens;
        _cancellation = cancellation;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        await _cancellation.CancelAsync( ctx, token );
        await _screens.ListAsync( ctx, 0, token );
    }
}

internal sealed class NoteButtonHandler : ITelegramButtonHandler
{
    private readonly NotesScreens _screens;
    private readonly NoteWorkflow _workflow;
    private readonly INoteRepository _notes;
    private readonly IOperationCancellationService _cancellation;

    public NoteButtonHandler( NotesScreens screens, NoteWorkflow workflow, INoteRepository notes, IOperationCancellationService cancellation )
    {
        _screens = screens;
        _workflow = workflow;
        _notes = notes;
        _cancellation = cancellation;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        if ( !additionalData.TryDeserialize( out NoteButtonData? data ) || data is null )
        {
            await NotesScreens.UnavailableAsync( ctx, token );
            return;
        }

        TelegramUser user = ctx.UserModel!.TelegramUser;
        if ( data.Action is NoteAction.Confirm or NoteAction.Cancel )
        {
            NoteChangeResult result = await _workflow.FinishAsync( user, data.Id, data.Action == NoteAction.Confirm, token );
            if ( result.Deleted )
            {
                await _screens.ListAsync( ctx, 0, token );
            }
            else
            {
                await ShowCardAsync( ctx, result.Note, token );
            }
            return;
        }

        await _cancellation.CancelAsync( ctx, token );
        switch ( data.Action )
        {
            case NoteAction.Page:
                await _screens.ListAsync( ctx, checked( (int)data.Id ), token );
                break;
            case NoteAction.Open:
                await ShowCardAsync( ctx, await _notes.FindAsync( user.UserId, data.Id, token ), token );
                break;
            case NoteAction.Add:
                await _workflow.BeginCreationAsync( user, token );
                await NotesScreens.EnterAsync( ctx, null, token );
                break;
            case NoteAction.Edit:
            case NoteAction.Delete:
                bool editing = data.Action == NoteAction.Edit;
                Draft? draft = await _workflow.BeginChangeAsync( user, data.Id, editing ? DraftType.EditNote : DraftType.DeleteNote, token );
                if ( draft is null )
                {
                    await NotesScreens.UnavailableAsync( ctx, token );
                }
                else if ( editing )
                {
                    await NotesScreens.EnterAsync( ctx, draft.Id, token );
                }
                else
                {
                    await NotesScreens.ConfirmAsync( ctx, draft.Id, null, token );
                }
                break;
        }
    }

    private static Task ShowCardAsync( TelegramContext ctx, Note? note, CancellationToken token )
    {
        return note is null ? NotesScreens.UnavailableAsync( ctx, token ) : NotesScreens.CardAsync( ctx, note, token );
    }
}
