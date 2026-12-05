using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Notes;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Notes;
using Moq;

namespace MeHome.Application.Tests;

public sealed class NoteTests
{
    [Theory]
    [InlineData( null )]
    [InlineData( "" )]
    [InlineData( " \t\n" )]
    public void EmptyTextCannotCreateOrReplaceNote( string? text )
    {
        Assert.ThrowsAny<ArgumentException>( () => new Note( 1, text! ) );
        Note note = new( 1, "original" );
        Assert.ThrowsAny<ArgumentException>( () => note.ChangeText( text! ) );
        Assert.Equal( "original", note.Text );
    }

    [Theory]
    [InlineData( true )]
    [InlineData( false )]
    public async Task EditRequiresCurrentConfirmationFromOwner( bool confirm )
    {
        TelegramUser owner = new( 1 );
        Note note = new( owner.UserId, "original" );
        DateTime created = note.CreationDateUtc;
        Assert.Equal( DateTimeKind.Utc, created.Kind );

        Mock<INoteRepository> notes = new();
        notes.Setup( r => r.FindAsync( owner.UserId, 20, default ) ).ReturnsAsync( note );
        Mock<IDraftRepository> drafts = new();
        NoteWorkflow workflow = new( notes.Object, drafts.Object, Mock.Of<IUnitOfWork>() );
        Draft draft = (await workflow.BeginChangeAsync( owner, 20, DraftType.EditNote, default ))!;
        drafts.Setup( r => r.FirstOrDefaultActiveAsync( owner.UserId, DraftType.EditNote, default ) ).ReturnsAsync( draft );

        const string proposed = "  первая строка\n<вторая строка>  ";
        await workflow.ProposeAsync( owner, proposed, default );
        await workflow.FinishAsync( owner, draft.Id + 1, true, default );
        TelegramUser other = new( 2 ) { State = TelegramUserState.NoteEditConfirmation };
        Assert.Null( await workflow.BeginChangeAsync( other, 20, DraftType.DeleteNote, default ) );
        await workflow.FinishAsync( other, draft.Id, true, default );
        Assert.False( draft.IsCompleted );
        Assert.Equal( "original", note.Text );

        NoteChangeResult result = await workflow.FinishAsync( owner, draft.Id, confirm, default );
        Assert.Same( note, result.Note );
        Assert.Equal( confirm ? proposed : "original", note.Text );
        Assert.Equal( created, note.CreationDateUtc );
        Assert.True( draft.IsCompleted );
        Assert.Null( draft.JsonValue );
        Assert.Equal( TelegramUserState.Free, owner.State );
        Assert.Null( (await workflow.FinishAsync( owner, draft.Id, true, default )).Note );
        Assert.Equal( confirm ? proposed : "original", note.Text );
    }

    [Theory]
    [InlineData( true )]
    [InlineData( false )]
    public async Task DeleteOnlyOnFirstConfirmation( bool confirm )
    {
        TelegramUser owner = new( 5 );
        Note note = new( owner.UserId, "original" );
        Mock<INoteRepository> notes = new();
        notes.Setup( r => r.FindAsync( owner.UserId, 20, default ) ).ReturnsAsync( note );
        Mock<IDraftRepository> drafts = new();
        NoteWorkflow workflow = new( notes.Object, drafts.Object, Mock.Of<IUnitOfWork>() );
        Draft draft = (await workflow.BeginChangeAsync( owner, 20, DraftType.DeleteNote, default ))!;
        drafts.Setup( r => r.FirstOrDefaultActiveAsync( owner.UserId, DraftType.DeleteNote, default ) ).ReturnsAsync( draft );

        notes.Verify( r => r.Remove( note ), Times.Never );
        Assert.Equal( confirm, (await workflow.FinishAsync( owner, draft.Id, confirm, default )).Deleted );
        Assert.False( (await workflow.FinishAsync( owner, draft.Id, true, default )).Deleted );
        notes.Verify( r => r.Remove( note ), confirm ? Times.Once : Times.Never );
    }

    [Fact]
    public async Task CreationStoresTextImmediatelyForAuthenticatedOwner()
    {
        TelegramUser owner = new( 47 );
        Mock<INoteRepository> notes = new();
        NoteWorkflow workflow = new( notes.Object, Mock.Of<IDraftRepository>(), Mock.Of<IUnitOfWork>() );
        await workflow.BeginCreationAsync( owner, default );
        Note note = await workflow.CreateAsync( owner, "  line 1\nline 2  ", default );

        Assert.Equal( owner.UserId, note.UserId );
        Assert.Equal( "  line 1\nline 2  ", note.Text );
        Assert.Equal( TelegramUserState.Free, owner.State );
        notes.Verify( r => r.AddAsync( note, default ), Times.Once );
    }
}
