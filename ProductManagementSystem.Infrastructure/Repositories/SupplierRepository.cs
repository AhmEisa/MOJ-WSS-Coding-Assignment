using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Infrastructure.Data;

namespace ProductManagementSystem.Infrastructure.Repositories
{
    public class SupplierRepository : Repository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Supplier?> GetLargestSupplierAsync()
        {
            return await _dbSet
                .Include(s => s.Products)
                .OrderByDescending(s => s.Products.Count)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Supplier>> GetAllWithProductCountAsync()
        {
            return await _dbSet
                .Include(s => s.Products)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdWithProductsAsync(int id)
        {
            return await _dbSet
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<int> GetProductCountAsync(int supplierId)
        {
            return await _dbSet
                .Where(s => s.Id == supplierId)
                .SelectMany(s => s.Products)
                .CountAsync();
        }
    }
} 