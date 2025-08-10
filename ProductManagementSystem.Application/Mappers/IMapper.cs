namespace ProductManagementSystem.Application.Mappers
{
    public interface IMapper<TEntity, TDto>
    {
        TDto MapToDto(TEntity entity);
        TEntity MapToEntity(TDto dto);
        IEnumerable<TDto> MapToDtoCollection(IEnumerable<TEntity> entities);
        IEnumerable<TEntity> MapToEntityCollection(IEnumerable<TDto> dtos);
    }
} 