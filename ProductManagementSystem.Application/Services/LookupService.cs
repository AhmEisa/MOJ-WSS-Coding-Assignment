using ProductManagementSystem.Domain.Enums;

namespace ProductManagementSystem.Application.Services
{
    public class LookupService : ILookupService
    {
        public async Task<IEnumerable<object>> GetQuantityPerUnitValuesAsync()
        {
            // Simulate async operation
            await Task.Delay(1);
            
            var values = Enum.GetValues(typeof(QuantityPerUnit))
                .Cast<QuantityPerUnit>()
                .Select(e => new
                {
                    value = (int)e,
                    label = e.ToString()
                })
                .ToList();

            return values;
        }
    }
} 