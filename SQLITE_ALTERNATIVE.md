# SQLite Alternative for Development

## Overview
If you want to continue development while setting up SQL Server, you can use SQLite as an alternative database. This is perfect for development and testing purposes.

## Benefits of SQLite for Development
- **No Installation Required**: SQLite is included with .NET
- **File-based**: Database is stored in a single file
- **Cross-platform**: Works on Windows, macOS, and Linux
- **Fast**: Excellent performance for development scenarios

## Implementation Steps

### Step 1: Add SQLite Package to Infrastructure Project
Add the following package reference to `ProductManagementSystem.Infrastructure/ProductManagementSystem.Infrastructure.csproj`:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
```

### Step 2: Create SQLite DbContext
Create a new file `ProductManagementSystem.Infrastructure/Data/SqliteApplicationDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Infrastructure.Data
{
    public class SqliteApplicationDbContext : DbContext
    {
        public SqliteApplicationDbContext(DbContextOptions<SqliteApplicationDbContext> options) : base(options)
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
                entity.Property(e => e.UnitPrice).HasColumnType("REAL");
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
```

### Step 3: Update API Project Configuration
Update `ProductManagementSystem.API/Program.cs` to use SQLite:

```csharp
// Add Entity Framework with SQLite
builder.Services.AddDbContext<SqliteApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection")));

// Comment out or remove the SQL Server configuration
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), 
//         b => b.MigrationsAssembly("ProductManagementSystem.API")));
```

### Step 4: Update Connection String
Update `ProductManagementSystem.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "SqliteConnection": "Data Source=ProductManagementSystem.db",
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ProductManagementSystem;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

### Step 5: Create SQLite Migration
Run the following commands from the API project directory:

```bash
dotnet ef migrations add InitialCreateSqlite --context SqliteApplicationDbContext
dotnet ef database update --context SqliteApplicationDbContext
```

## Switching Back to SQL Server

When you're ready to use SQL Server:

1. **Install SQL Server** following the main setup guide
2. **Update Program.cs** to use the SQL Server DbContext
3. **Update connection string** in appsettings.json
4. **Run SQL Server migration**: `dotnet ef database update`

## Current Status

- ✅ **Migration Created**: SQL Server migration is ready
- ✅ **Database Schema**: Tables and relationships defined
- ✅ **Seed Data**: Initial data prepared
- ⏳ **Database Creation**: Waiting for SQL Server setup

## Next Steps

1. **Choose your approach**:
   - Set up SQL Server (recommended for production-like environment)
   - Use SQLite for development (faster to get started)
2. **Complete database setup**
3. **Proceed to Step 3**: Domain Models & Validation

## Recommendation

For learning purposes and to complete the assignment requirements, I recommend:
1. **Start with SQLite** to continue development immediately
2. **Set up SQL Server** in parallel for the final implementation
3. **Switch to SQL Server** once it's properly configured

This approach ensures you can continue building the application while learning about database setup and configuration. 