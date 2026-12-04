using MeHome.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MeHome.DataAccess.SQLite.Configurations;

public class ProductBatchConfiguration : IEntityTypeConfiguration<ProductBatch>
{
    public void Configure( EntityTypeBuilder<ProductBatch> builder )
    {
        builder.ToTable( "ProductBatches" );

        builder.HasKey( x => x.Id );
        builder.Property( x => x.Id );

        builder.Property( x => x.Count ).IsRequired();
        builder.Property( x => x.AdditionDateTimeUtc ).IsRequired();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey( x => x.ProductId )
            .OnDelete( DeleteBehavior.Cascade );
    }
}
