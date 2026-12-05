using MeHome.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class UserActionLogConfiguration : IEntityTypeConfiguration<UserActionLog>
{
    public void Configure( EntityTypeBuilder<UserActionLog> builder )
    {
        builder.ToTable( "UserActionLogs" );

        builder.HasKey( x => x.Id );
        builder.Property( x => x.Id ).IsRequired();
        builder.Property( x => x.UserId ).IsRequired();
        builder.HasOne<User>().WithMany().HasForeignKey( x => x.UserId ).OnDelete( DeleteBehavior.NoAction );
        builder.Property( x => x.Value );
        builder.Property( x => x.ActionType ).IsRequired();
        builder.Property( x => x.CreationDateUtc ).IsRequired();
    }
}
