using ProductManagementSystem.Domain.Enums;

namespace ProductManagementSystem.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object for Product
    /// </summary>
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public QuantityPerUnit QuantityPerUnit { get; set; }
        public int ReorderLevel { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public int UnitsOnOrder { get; set; }
        public bool NeedsReorder { get; set; }
    }
} 