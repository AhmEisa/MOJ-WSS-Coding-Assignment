using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Infrastructure.Data;

namespace ProductManagementSystem.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsNeedingReorderAsync()
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .Where(p => p.UnitsInStock <= p.ReorderLevel)
                .ToListAsync();
        }

        public async Task<Product?> GetProductWithMinimumOrdersAsync()
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .OrderBy(p => p.UnitsOnOrder)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .Where(p => p.Name.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllWithSupplierAsync()
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdWithSupplierAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProductsBySupplierAsync(int supplierId)
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .Where(p => p.SupplierId == supplierId)
                .ToListAsync();
        }
    }
} 