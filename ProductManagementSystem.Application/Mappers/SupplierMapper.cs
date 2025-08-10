using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Mappers
{
    public class SupplierMapper : IMapper<Supplier, SupplierDto>
    {
        public SupplierDto MapToDto(Supplier entity)
        {
            return new SupplierDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ProductCount = entity.Products?.Count ?? 0
            };
        }

        public Supplier MapToEntity(SupplierDto dto)
        {
            return new Supplier
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }

        public IEnumerable<SupplierDto> MapToDtoCollection(IEnumerable<Supplier> entities)
        {
            return entities.Select(MapToDto);
        }

        public IEnumerable<Supplier> MapToEntityCollection(IEnumerable<SupplierDto> dtos)
        {
            return dtos.Select(MapToEntity);
        }
    }
} 