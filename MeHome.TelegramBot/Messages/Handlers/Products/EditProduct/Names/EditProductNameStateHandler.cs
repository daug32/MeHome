using MeHome.Application.DataAccess;
using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Application.Products;
using MeHome.Entities;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.TelegramBot.Messages.Contexts;
using MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Implementation;
using MeHome.TelegramBot.Messages.Handlers.StateHandlers;

namespace MeHome.TelegramBot.Messages.Handlers.Products.EditProduct.Names;

public class EditProductNameStateHandler : IBotStateHandler
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;
    private readonly IEditProductMessageSender _editProductMessageSender;
    private readonly IEditProductCancellationService _editProductCancellationService;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TelegramUserState State { get; } = TelegramUserState.UpdateProduct_WaitingProductName;

    public EditProductNameStateHandler( 
        IDraftRepository draftRepository,
        IDraftService draftService, 
        IEditProductCancellationService editProductCancellationService,
        IEditProductMessageSender editProductMessageSender,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
        _editProductCancellationService = editProductCancellationService;
        _editProductMessageSender = editProductMessageSender;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync( TelegramContext ctx, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.UpdateProduct, token );
        UpdateProductDraft? prevProductDraft = _draftService.DeserializeDraft<UpdateProductDraft>( draft );
        Product? product = prevProductDraft == null
            ? null
            : await _productRepository.SingleOrDefaultAsync(
                x => x.Id == prevProductDraft.ProductId,
                token );
        
        if ( product is null )
        {
            await _editProductCancellationService.CancelAsync( ctx, true, token );
            return;
        }

        string? productNewName = Product.SerializeName( ctx.Message );
        if ( String.IsNullOrWhiteSpace( productNewName ) )
        {
            await ctx.SendMessage( 
                ctx.Resources.Edit_NameExpected( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        if ( await _productRepository.AnyAsync( x => x.Name == productNewName, token ) )
        {
            await ctx.SendMessage(
                ctx.Resources.Edit_NameAlreadyExists( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        product.Update( new UpdateProductCommand(
            productNewName,
            product.ExpirationDays,
            product.RequiredCount,
            product.GroupType ) );
        ctx.UserModel.TelegramUser.State = TelegramUserState.Free;
        await _draftService.CompleteDraftAsync( ctx.UserModel.User.Id, draft, token );
        await _unitOfWork.SaveChangesAsync( token );

        await _editProductMessageSender.SendMessageAsync(
            ctx,
            product,
            ctx.Resources.Edit_NameChanged( ctx.Locale ),
            token );
    }
}
