using System;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Supplier, SupplierDto> _supplierMapper;

        public SupplierService(
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IMapper<Supplier, SupplierDto> supplierMapper)
        {
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _supplierMapper = supplierMapper;
        }

        public async Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync()
        {
            var suppliers = await _supplierRepository.GetAllWithProductCountAsync();
            return suppliers.Select(s => _supplierMapper.MapToDto(s));
        }

        public async Task<SupplierDto?> GetSupplierByIdAsync(int id)
        {
            var supplier = await _supplierRepository.GetByIdWithProductsAsync(id);
            if (supplier == null)
                return null;

            return _supplierMapper.MapToDto(supplier);
        }

        public async Task<SupplierDto?> GetLargestSupplierAsync()
        {
            var supplier = await _supplierRepository.GetLargestSupplierAsync();
            if (supplier == null)
                return null;

            return _supplierMapper.MapToDto(supplier);
        }

        public async Task<SupplierDto> CreateSupplierAsync(SupplierDto supplierDto)
        {
            var supplier = new Supplier
            {
                Name = supplierDto.Name
            };
            
            await _supplierRepository.AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();

            // Reload with products for mapping
            var createdSupplier = await _supplierRepository.GetByIdWithProductsAsync(supplier.Id);
            if (createdSupplier == null)
                throw new InvalidOperationException("Failed to create supplier");
                
            return _supplierMapper.MapToDto(createdSupplier);
        }

        public async Task<SupplierDto> UpdateSupplierAsync(int id, SupplierDto supplierDto)
        {
            var existingSupplier = await _supplierRepository.GetByIdAsync(id);
            if (existingSupplier == null)
                throw new SupplierNotFoundException(id);

            existingSupplier.Name = supplierDto.Name;
            
            await _supplierRepository.UpdateAsync(existingSupplier);
            await _unitOfWork.SaveChangesAsync();

            // Reload with products for mapping
            var updatedSupplier = await _supplierRepository.GetByIdWithProductsAsync(id);
            if (updatedSupplier == null)
                throw new InvalidOperationException("Failed to update supplier");
                
            return _supplierMapper.MapToDto(updatedSupplier);
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _supplierRepository.GetByIdWithProductsAsync(id);
            if (supplier == null)
                return false;

            // Check if supplier has products
            if (supplier.Products.Any())
                throw new ValidationException("Cannot delete supplier with existing products");

            await _supplierRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
} 