using MeHome.Entities.Telegram;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class TelegramCallbackConfiguration : IEntityTypeConfiguration<TelegramCallback>
{
    public void Configure( EntityTypeBuilder<TelegramCallback> builder )
    {
        builder.ToTable( "TelegramCallbacks" );

        builder.HasKey( x => x.Id );
        builder
            .Property( x => x.Id )
            .ValueGeneratedNever()
            .HasMaxLength( TelegramCallback.IdLength )
            .IsRequired();

        builder
            .Property( x => x.AdditionalData );

        builder
            .Property( x => x.HandlerTypeName )
            .HasMaxLength( TelegramCallback.HandlerTypeNameMaxLength )
            .IsRequired();
    }
}
