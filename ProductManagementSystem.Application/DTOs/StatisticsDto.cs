namespace ProductManagementSystem.Application.DTOs
{
    public class StatisticsDto
    {
        public int TotalProducts { get; set; }
        public int TotalSuppliers { get; set; }
        public IEnumerable<ProductDto> ProductsNeedingReorder { get; set; } = Enumerable.Empty<ProductDto>();
        public int ProductsNeedingReorderCount { get; set; }
        public SupplierDto? LargestSupplier { get; set; }
        public int LargestSupplierProductCount { get; set; }
        public ProductDto? ProductWithMinimumOrders { get; set; }
    }
} 