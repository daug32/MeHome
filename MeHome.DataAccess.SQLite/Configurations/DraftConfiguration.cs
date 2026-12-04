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
        builder.Property( x => x.CreationDateUtc ).IsRequired();
        builder.Property( x => x.UpdateDateUtc ).IsRequired();
        builder.Property( x => x.Type ).IsRequired();
        builder.Property( x => x.JsonValue ).IsRequired( false );
        builder.Property( x => x.IsCompleted ).HasDefaultValue( false ).IsRequired();
    }
}