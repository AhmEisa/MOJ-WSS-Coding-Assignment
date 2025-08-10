using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Domain.Enums;

namespace ProductManagementSystem.Application.Mappers
{
    public static class CreateUpdateMapper
    {
        public static Product MapCreateDtoToProduct(CreateProductDto dto)
        {
            return new Product
            {
                Name = dto.Name,
                QuantityPerUnit = (QuantityPerUnit)dto.QuantityPerUnit,
                ReorderLevel = dto.ReorderLevel,
                SupplierId = dto.SupplierId,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                UnitsOnOrder = dto.UnitsOnOrder
            };
        }

        public static void MapUpdateDtoToProduct(UpdateProductDto dto, Product product)
        {
            product.Name = dto.Name;
            product.QuantityPerUnit = (QuantityPerUnit)dto.QuantityPerUnit;
            product.ReorderLevel = dto.ReorderLevel;
            product.SupplierId = dto.SupplierId;
            product.UnitPrice = dto.UnitPrice;
            product.UnitsInStock = dto.UnitsInStock;
            product.UnitsOnOrder = dto.UnitsOnOrder;
        }

        public static Supplier MapCreateDtoToSupplier(CreateSupplierDto dto)
        {
            return new Supplier
            {
                Name = dto.Name
            };
        }

        public static void MapUpdateDtoToSupplier(UpdateSupplierDto dto, Supplier supplier)
        {
            supplier.Name = dto.Name;
        }
    }
} 