using MeHome.Application.Drafts;
using MeHome.Application.Drafts.Datas;
using MeHome.Entities.Drafts;
using MeHome.Entities.Products;
using MeHome.Entities.Telegram;
using MeHome.TelegramBot.Messages.Common;
using MeHome.TelegramBot.Messages.Contexts;

namespace MeHome.TelegramBot.Messages.Handlers.Products.CreateProduct._6_FillGroup;

public class StartStepButtonHandler : ITelegramButtonHandler
{
    private readonly IDraftRepository _draftRepository;
    private readonly IDraftService _draftService;

    public StartStepButtonHandler( IDraftRepository draftRepository, IDraftService draftService )
    {
        _draftRepository = draftRepository;
        _draftService = draftService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        Draft? draft = await _draftRepository.FirstOrDefaultActiveAsync( ctx.UserModel.User.Id, DraftType.CreateProduct, token );
        CreateProductDraft? productDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );

        if ( productDraft is null )
        {
            await ctx.SendMessage(
                ctx.Resources.Draft_NotFound( ctx.Locale ),
                x => x.AddButton<ListProductsButtonHandler>( ctx.Resources.Products_Back( ctx.Locale ) ),
                token );
            return;
        }

        await ctx.SendMessage(
            ctx.Resources.Product_SelectGroup( productDraft.Name, ctx.Locale ),
            keyboard =>
            {
                foreach ( ProductGroupType groupType in Enum.GetValues<ProductGroupType>().OrderBy( x => x ) )
                {
                    keyboard
                        .AddNewRow()
                        .AddButton<ButtonHandler, ButtonHandler.InlineData>(
                            ctx.Resources.TranslateGroup( groupType, ctx.Locale ),
                            new ButtonHandler.InlineData()
                            {
                                GroupType = groupType
                            } );
                }

                return keyboard;
            },
            token );
    }
}
