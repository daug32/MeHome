using MeHome.Entities;
using MeHome.Entities.Drafts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class DraftConfiguration : IEntityTypeConfiguration<Draft>
{
    public void Configure( EntityTypeBuilder<Draft> builder )
    {
        builder.ToTable( "Drafts" );

        builder.HasKey( x => x.Id );
        builder.Property( x => x.Id );
        builder.HasOne<User>().WithMany().HasForeignKey( x => x.UserId ).OnDelete( DeleteBehavior.NoAction );
        builder.HasIndex( x => new { x.UserId, x.Type, x.IsCompleted } );
        builder.Property( x => x.CreationDateUtc ).IsRequired();
        builder.Property( x => x.UpdateDateUtc ).IsRequired();
        builder.Property( x => x.Type ).IsRequired();
        builder.Property( x => x.JsonValue ).IsRequired( false );
        builder.Property( x => x.IsCompleted ).HasDefaultValue( false ).IsRequired();
    }
}
