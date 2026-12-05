using MeHome.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure( EntityTypeBuilder<Product> builder )
    {
        builder.ToTable( "Products" );

        builder.HasKey( x => x.Id );
        builder.Property( x => x.Id );
        builder.Property( x => x.Name ).IsRequired();
        builder.HasIndex( x => x.Name ).IsUnique();
        builder.Property( x => x.Unit ).HasDefaultValue( ProductUnit.Piece ).IsRequired();
        builder.Property( x => x.GroupType ).HasDefaultValue( ProductGroupType.Other ).IsRequired();
        builder.Property( x => x.ExpirationDays ).IsRequired();
        builder.Property( x => x.RequiredCount ).IsRequired();
        builder.Property( x => x.DefaultCountDecrement ).IsRequired();
    }
}
