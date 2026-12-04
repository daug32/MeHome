using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.SetProductBatchCount;

public class SetProductBatchCountByDateStepHandler : ISetProductBatchCountByDateStepHandler
{
    private readonly IDraftService _draftService;
    private readonly IUnitOfWork _unitOfWork;

    public SetProductBatchCountByDateStepHandler( IDraftService draftService, IUnitOfWork unitOfWork )
    {
        _draftService = draftService;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessStepAsync( long batchId, TelegramContext ctx, CancellationToken token )
    {
        ctx.UserModel.TelegramUser.State = TelegramUserState.ProductBatch_WaitingSettingCount;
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
            ctx.Resources.Batch_RemainingCountPrompt( ctx.Locale ),
            x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
            token );
    }
}