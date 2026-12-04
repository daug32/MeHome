using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.Products.Implementation;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._5_Confirmation;

public class ButtonHandler : ITelegramButtonHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly ICreateProductStateCancellationService _createProductStateCancellationService;
    private readonly ISendProductsListService _sendProductsListService;
    private readonly IProductBatchRepository _productBatchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ButtonHandler(
        IProductRepository productRepository,
        IDraftRepository draftRepository,
        IDraftService draftService, 
        ICreateProductStateCancellationService createProductStateCancellationService,
        ISendProductsListService sendProductsListService, 
        IProductBatchRepository productBatchRepository,
        IUnitOfWork unitOfWork )
    {
        _productRepository = productRepository;
        _draftRepository = draftRepository;
        _draftService = draftService;
        _createProductStateCancellationService = createProductStateCancellationService;
        _sendProductsListService = sendProductsListService;
        _productBatchRepository = productBatchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        CreateProductDraft? productDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );

        if ( draft is null || productDraft is null || ctx.UserModel.TelegramUser.State != TelegramUserState.CreateProduct_WaitingConfirmation )
        {
            await _createProductStateCancellationService.CancelProductCreationAsync( ctx, true, token );
            return;
        }

        var product = new Product( productDraft.Name!, 1, productDraft.Unit );
        product.Update( new UpdateProductCommand( 
            productDraft.Name,
            productDraft.ExpirationDays, 
            productDraft.RequiredCount,
            Enum.IsDefined( productDraft.GroupType ) ? productDraft.GroupType : ProductGroupType.Other ) );
        await _productRepository.AddAsync( product, token );
        await _unitOfWork.SaveChangesAsync( token );

        if ( productDraft.ActualCount > 0 )
        {
            var productBatch = new ProductBatch( product.Id, productDraft.ActualCount );
            await _productBatchRepository.AddAsync( productBatch, token );
        }

        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;

        await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );

        await _sendProductsListService.SendProductsListAsync(
            ctx,
            ctx.Resources.Create_Completed( product.GetPrettyName(), ctx.Locale ),
            token );
    }
}