using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Mappers
{
    public class ProductMapper : IMapper<Product, ProductDto>
    {
        public ProductDto MapToDto(Product entity)
        {
            return new ProductDto
            {
                Id = entity.Id,
                Name = entity.Name,
                QuantityPerUnit = entity.QuantityPerUnit,
                ReorderLevel = entity.ReorderLevel,
                SupplierId = entity.SupplierId,
                UnitPrice = entity.UnitPrice,
                UnitsInStock = entity.UnitsInStock,
                UnitsOnOrder = entity.UnitsOnOrder,
                SupplierName = entity.Supplier?.Name ?? string.Empty,
                NeedsReorder = entity.NeedsReorder
            };
        }

        public Product MapToEntity(ProductDto dto)
        {
            return new Product
            {
                Id = dto.Id,
                Name = dto.Name,
                QuantityPerUnit = dto.QuantityPerUnit,
                ReorderLevel = dto.ReorderLevel,
                SupplierId = dto.SupplierId,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                UnitsOnOrder = dto.UnitsOnOrder
            };
        }

        public IEnumerable<ProductDto> MapToDtoCollection(IEnumerable<Product> entities)
        {
            return entities.Select(MapToDto);
        }

        public IEnumerable<Product> MapToEntityCollection(IEnumerable<ProductDto> dtos)
        {
            return dtos.Select(MapToEntity);
        }
    }
} 