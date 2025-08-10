using System;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Product, ProductDto> _productMapper;

        public ProductService(
            IProductRepository productRepository,
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IMapper<Product, ProductDto> productMapper)
        {
            _productRepository = productRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _productMapper = productMapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllWithSupplierAsync();
            return products.Select(p => _productMapper.MapToDto(p));
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdWithSupplierAsync(id);
            if (product == null)
                return null;

            return _productMapper.MapToDto(product);
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ValidationException("Search term cannot be empty");

            var products = await _productRepository.SearchProductsAsync(searchTerm);
            return products.Select(p => _productMapper.MapToDto(p));
        }

        public async Task<IEnumerable<ProductDto>> GetProductsNeedingReorderAsync()
        {
            var products = await _productRepository.GetProductsNeedingReorderAsync();
            return products.Select(p => _productMapper.MapToDto(p));
        }

        public async Task<ProductDto?> GetProductWithMinimumOrdersAsync()
        {
            var product = await _productRepository.GetProductWithMinimumOrdersAsync();
            if (product == null)
                return null;

            return _productMapper.MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
        {
            // Validate supplier exists
            var supplier = await _supplierRepository.GetByIdAsync(productDto.SupplierId);
            if (supplier == null)
                throw new SupplierNotFoundException(productDto.SupplierId);

            var product = new Product
            {
                Name = productDto.Name,
                QuantityPerUnit = productDto.QuantityPerUnit,
                ReorderLevel = productDto.ReorderLevel,
                SupplierId = productDto.SupplierId,
                UnitPrice = productDto.UnitPrice,
                UnitsInStock = productDto.UnitsInStock,
                UnitsOnOrder = productDto.UnitsOnOrder
            };
            
            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            // Reload with supplier for mapping
            var createdProduct = await _productRepository.GetByIdWithSupplierAsync(product.Id);
            if (createdProduct == null)
                throw new InvalidOperationException("Failed to create product");
                
            return _productMapper.MapToDto(createdProduct);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, ProductDto productDto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
                throw new ProductNotFoundException(id);

            // Validate supplier exists if changing
            if (productDto.SupplierId != existingProduct.SupplierId)
            {
                var supplier = await _supplierRepository.GetByIdAsync(productDto.SupplierId);
                if (supplier == null)
                    throw new SupplierNotFoundException(productDto.SupplierId);
            }

            existingProduct.Name = productDto.Name;
            existingProduct.QuantityPerUnit = productDto.QuantityPerUnit;
            existingProduct.ReorderLevel = productDto.ReorderLevel;
            existingProduct.SupplierId = productDto.SupplierId;
            existingProduct.UnitPrice = productDto.UnitPrice;
            existingProduct.UnitsInStock = productDto.UnitsInStock;
            existingProduct.UnitsOnOrder = productDto.UnitsOnOrder;
            
            await _productRepository.UpdateAsync(existingProduct);
            await _unitOfWork.SaveChangesAsync();

            // Reload with supplier for mapping
            var updatedProduct = await _productRepository.GetByIdWithSupplierAsync(id);
            if (updatedProduct == null)
                throw new InvalidOperationException("Failed to update product");
                
            return _productMapper.MapToDto(updatedProduct);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            await _productRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
} 