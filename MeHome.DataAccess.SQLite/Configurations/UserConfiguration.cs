using MeHome.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure( EntityTypeBuilder<User> builder )
    {
        builder.ToTable( "Users" );

        builder.HasKey( user => user.Id );

        builder.Property( user => user.Username ).IsRequired().HasMaxLength( 256 );
        builder.HasIndex( user => user.Username ).IsUnique();
    }
}
