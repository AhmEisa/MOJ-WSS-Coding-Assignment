namespace ProductManagementSystem.Application.Services
{
    public interface ILookupService
    {
        Task<IEnumerable<object>> GetQuantityPerUnitValuesAsync();
    }
} 