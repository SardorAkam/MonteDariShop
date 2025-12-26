using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.CategoryId);

        builder.Property(c => c.CategoryId)
               .ValueGeneratedOnAdd();

        builder.Property(c => c.CategoryName)
               .IsRequired()
               .HasMaxLength(150);

        builder.HasIndex(c => c.CategoryName)
               .IsUnique();
    }
}
