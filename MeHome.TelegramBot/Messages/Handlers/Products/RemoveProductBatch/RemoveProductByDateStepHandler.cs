using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.RemoveProductBatch;

public class RemoveProductByDateStepHandler : IRemoveProductByDateStepHandler
{
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveProductByDateStepHandler( 
        IDraftService draftService,
        IUnitOfWork unitOfWork )
    {
        _draftService = draftService;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( long batchId, TelegramContext ctx, CancellationToken token )
    {
        ctx.UserModel.TelegramUser.State = TelegramUserState.ProductBatch_WaitingRemovingCount;
        await _draftService.CreateDraft( 
            ctx.UserModel.User.Id,
            DraftType.RemoveProductBatch, 
            new RemoveProductBatchDraft()
            {
                BatchId = batchId,
            }, 
            token );
        await _unitOfWork.SaveChangesAsync( token );

        await ctx.SendMessage( 
            ctx.Resources.Batch_UsedCountPrompt( ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}