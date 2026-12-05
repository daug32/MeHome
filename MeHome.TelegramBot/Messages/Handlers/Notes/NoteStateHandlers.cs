using MeHome.Application.Notes;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Notes;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Notes;

internal sealed class CreateNoteTextHandler : IBotStateHandler
{
    private readonly NoteWorkflow _workflow;
    public TelegramUserState State => TelegramUserState.NoteCreationText;

    public CreateNoteTextHandler( NoteWorkflow workflow )
    {
        _workflow = workflow;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        if ( String.IsNullOrWhiteSpace( ctx.Message ) )
        {
            await NotesScreens.EnterAsync( ctx, null, token );
            return;
        }

        Note note = await _workflow.CreateAsync( ctx.UserModel!.TelegramUser, ctx.Message, token );
        await NotesScreens.CardAsync( ctx, note, token );
    }
}

internal sealed class EditNoteTextHandler : IBotStateHandler
{
    private readonly NoteWorkflow _workflow;
    public TelegramUserState State => TelegramUserState.NoteEditText;

    public EditNoteTextHandler( NoteWorkflow workflow )
    {
        _workflow = workflow;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        if ( String.IsNullOrWhiteSpace( ctx.Message ) )
        {
            await ctx.SendMessage( ctx.Resources.Notes_EnterEdit( ctx.Locale ), token );
            return;
        }

        Draft? draft = await _workflow.ProposeAsync( ctx.UserModel!.TelegramUser, ctx.Message, token );
        if ( draft is null )
        {
            await NotesScreens.UnavailableAsync( ctx, token );
            return;
        }

        await NotesScreens.ConfirmAsync( ctx, draft.Id, ctx.Message, token );
    }
}

internal abstract class NoteConfirmationHandler : IBotStateHandler
{
    public abstract TelegramUserState State { get; }

    public Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        return ctx.SendMessage( ctx.Resources.Notes_UseButtons( ctx.Locale ), token );
    }
}

internal sealed class EditNoteConfirmationHandler : NoteConfirmationHandler
{
    public override TelegramUserState State => TelegramUserState.NoteEditConfirmation;
}

internal sealed class DeleteNoteConfirmationHandler : NoteConfirmationHandler
{
    public override TelegramUserState State => TelegramUserState.NoteDeleteConfirmation;
}
