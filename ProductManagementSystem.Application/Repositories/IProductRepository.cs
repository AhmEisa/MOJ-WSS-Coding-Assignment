using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsNeedingReorderAsync();
        Task<Product?> GetProductWithMinimumOrdersAsync();
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetProductsBySupplierAsync(int supplierId);
        Task<IEnumerable<Product>> GetAllWithSupplierAsync();
        Task<Product?> GetByIdWithSupplierAsync(int id);
    }
} 