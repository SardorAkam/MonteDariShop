using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.UserId);

        builder.Property(u => u.UserId)
               .ValueGeneratedOnAdd();

        builder.Property(u => u.UserName)
               .IsRequired();

        builder.HasIndex(u => u.UserName)
               .IsUnique();


        builder.Property(u => u.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(u => u.LastName)
               .HasMaxLength(100);

        builder.Property(u => u.Email)
               .IsRequired()
               .HasMaxLength(256);

        builder.HasIndex(u => u.Email)
               .IsUnique();

        builder.Property(u => u.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(u => u.Role)
               .IsRequired()
               .HasConversion<string>(); // stores enum as string

        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.User)
            .HasForeignKey(rf => rf.UserId);
    }
}
