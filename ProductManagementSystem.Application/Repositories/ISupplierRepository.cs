using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Repositories
{
    public interface ISupplierRepository : IRepository<Supplier>
    {
        Task<Supplier?> GetLargestSupplierAsync();
        Task<int> GetProductCountAsync(int supplierId);
        Task<IEnumerable<Supplier>> GetAllWithProductCountAsync();
        Task<Supplier?> GetByIdWithProductsAsync(int id);
    }
} 