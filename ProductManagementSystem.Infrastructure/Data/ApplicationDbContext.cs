using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework DbContext for the application
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.QuantityPerUnit).IsRequired();
                
                // Configure relationship with Supplier
                entity.HasOne(e => e.Supplier)
                      .WithMany(e => e.Products)
                      .HasForeignKey(e => e.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Supplier entity
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Name = "ABC Suppliers" },
                new Supplier { Id = 2, Name = "XYZ Corporation" },
                new Supplier { Id = 3, Name = "Global Trading Co." }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Premium Rice",
                    QuantityPerUnit = Domain.Enums.QuantityPerUnit.Kilo,
                    ReorderLevel = 50,
                    SupplierId = 1,
                    UnitPrice = 2.99m,
                    UnitsInStock = 100,
                    UnitsOnOrder = 0
                },
                new Product
                {
                    Id = 2,
                    Name = "Organic Tomatoes",
                    QuantityPerUnit = Domain.Enums.QuantityPerUnit.Box,
                    ReorderLevel = 20,
                    SupplierId = 2,
                    UnitPrice = 15.99m,
                    UnitsInStock = 15,
                    UnitsOnOrder = 10
                }
            );
        }
    }
} 