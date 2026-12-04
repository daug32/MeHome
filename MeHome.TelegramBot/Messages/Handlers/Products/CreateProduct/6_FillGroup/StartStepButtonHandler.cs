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
    private readonly IDraftService _draftService;

    public StartStepButtonHandler( IDraftService draftService )
    {
        _draftService = draftService;
    }

    public async Task HandleAsync( TelegramContext ctx, TelegramCallback additionalData, CancellationToken token )
    {
        Draft? draft = await _draftService.FindDraftAsync( DraftType.CreateProduct, token );
        CreateProductDraft? productDraft = _draftService.DeserializeDraft<CreateProductDraft>( draft );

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