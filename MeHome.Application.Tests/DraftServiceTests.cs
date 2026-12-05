using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Users.Services;
using MeHome.Entities.Drafts;
using Moq;

namespace MeHome.Application.Tests;

public class DraftServiceTests
{
    [Fact]
    public async Task UpdateDraftRejectsAnotherUsersDraftAsync()
    {
        Draft draft = new( 1, DraftType.CreateProduct );
        draft.Update( new UpdateDraftCommand( """{"Name":"Milk"}""" ) );
        DateTime updatedAt = draft.UpdateDateUtc;
        DraftService service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>( () =>
            service.UpdateDraft( 2, draft, new CreateProductDraft { Name = "Tea" }, CancellationToken.None ) );

        Assert.Equal( """{"Name":"Milk"}""", draft.JsonValue );
        Assert.Equal( updatedAt, draft.UpdateDateUtc );
    }

    [Fact]
    public async Task CompleteDraftRejectsAnotherUsersDraftAsync()
    {
        Draft draft = new( 1, DraftType.AddProductBatch );
        DateTime updatedAt = draft.UpdateDateUtc;

        await Assert.ThrowsAsync<InvalidOperationException>( () =>
            CreateService().CompleteDraftAsync( 2, draft, CancellationToken.None ) );

        Assert.False( draft.IsCompleted );
        Assert.Equal( updatedAt, draft.UpdateDateUtc );
    }

    private static DraftService CreateService()
    {
        return new DraftService(
            new Mock<IUnitOfWork>( MockBehavior.Strict ).Object,
            new Mock<IUserActionLoggerService>( MockBehavior.Strict ).Object,
            new Mock<IDraftRepository>( MockBehavior.Strict ).Object );
    }
}
