using MeHome.Entities;
using MeHome.Entities.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

internal sealed class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure( EntityTypeBuilder<Note> builder )
    {
        builder.ToTable( "Notes", table => table.HasCheckConstraint( "CK_Notes_Text", "Text <> ''" ) );
        builder.HasKey( n => n.Id );
        builder.HasOne<User>().WithMany().HasForeignKey( n => n.UserId ).OnDelete( DeleteBehavior.NoAction );
        builder.Property( n => n.Text ).IsRequired();
        builder.Property( n => n.CreationDateUtc ).IsRequired()
            .HasConversion( date => date, date => DateTime.SpecifyKind( date, DateTimeKind.Utc ) );
        builder.HasIndex( nameof( Note.UserId ), nameof( Note.CreationDateUtc ), nameof( Note.Id ) );
    }
}
