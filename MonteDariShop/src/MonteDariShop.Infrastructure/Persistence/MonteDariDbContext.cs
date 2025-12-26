using Microsoft.EntityFrameworkCore;
using MonteDariShop.Domain.Entities;
using MonteDariShop.Infrastructure.Persistence.Configurations;

namespace MonteDariShop.Infrastructure.Persistence
{
    public class MonteDariDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public MonteDariDbContext(DbContextOptions<MonteDariDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());

        }
    }
}
