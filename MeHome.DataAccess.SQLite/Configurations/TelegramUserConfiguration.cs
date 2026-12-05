using MeHome.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class TelegramUserConfiguration : IEntityTypeConfiguration<TelegramUser>
{
    public void Configure( EntityTypeBuilder<TelegramUser> builder )
    {
        builder.ToTable( "TelegramUsers" );

        builder.HasKey( x => x.Id );
        builder.HasOne( x => x.Settings ).WithOne().HasForeignKey<BotSettings>( x => x.TelegramUserId );
        builder.Navigation( x => x.Settings ).AutoInclude();
        builder.Property( x => x.Id );

        builder.Property( x => x.State ).HasDefaultValue( TelegramUserState.Free ).IsRequired();

        builder.Property( x => x.RegistrationKey ).HasMaxLength( 64 );
        builder.HasIndex( x => x.RegistrationKey ).IsUnique();

        builder.Property( x => x.RegistrationKeyExpirationDateTimeUtc );

        builder.Property( x => x.TelegramId );
        builder.HasIndex( x => x.TelegramId ).IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey( telegramUser => telegramUser.UserId )
            .OnDelete( DeleteBehavior.Cascade );
    }
}
