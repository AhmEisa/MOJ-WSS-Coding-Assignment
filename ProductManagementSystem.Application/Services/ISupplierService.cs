using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Services
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
        Task<SupplierDto?> GetSupplierByIdAsync(int id);
        Task<SupplierDto> CreateSupplierAsync(SupplierDto supplierDto);
        Task<SupplierDto> UpdateSupplierAsync(int id, SupplierDto supplierDto);
        Task<bool> DeleteSupplierAsync(int id);
        Task<SupplierDto?> GetLargestSupplierAsync();
    }
} 