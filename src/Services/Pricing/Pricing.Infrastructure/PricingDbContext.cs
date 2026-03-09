using Microsoft.EntityFrameworkCore;
using Pricing.Domain;

namespace Pricing.Infrastructure
{
    public class PricingDbContext : DbContext
    {
        public PricingDbContext(DbContextOptions<PricingDbContext> options) : base(options)
        {
        }

        public DbSet<PricingRecord> PricingRecords { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UploadJob> UploadJobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Region).IsRequired().HasMaxLength(50);
            });
            modelBuilder.Entity<PricingRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StoreId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SKU).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Date).IsRequired();
                entity.Property(e => e.Region).IsRequired().HasMaxLength(50);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });
        }
    }
}
