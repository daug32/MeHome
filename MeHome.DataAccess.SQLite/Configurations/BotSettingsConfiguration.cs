using MeHome.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

internal sealed class BotSettingsConfiguration : IEntityTypeConfiguration<BotSettings>
{
    public void Configure( EntityTypeBuilder<BotSettings> builder )
    {
        builder.ToTable( "BotSettings" );
        builder.HasKey( x => x.TelegramUserId );
        builder.HasIndex( x => x.ReminderTimeMsk );
    }
}
