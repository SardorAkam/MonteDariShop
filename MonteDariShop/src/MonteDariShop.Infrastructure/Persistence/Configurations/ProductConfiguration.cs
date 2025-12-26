using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.ProductId);

        builder.Property(p => p.ProductId)
               .ValueGeneratedOnAdd();

        builder.Property(p => p.ProductName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(p => p.ProductPrice)
               .IsRequired()
               .HasPrecision(18, 2);

        builder.Property(p => p.ProductDescription)
               .HasMaxLength(1000);

        builder.Property(p => p.CategoryId)
               .IsRequired();

        builder.HasIndex(p => p.ProductName);

        builder.HasOne<Category>()
       .WithMany()
       .HasForeignKey(p => p.CategoryId);
    }
}
