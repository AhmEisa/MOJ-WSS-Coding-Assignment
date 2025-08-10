namespace ProductManagementSystem.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object for Supplier
    /// </summary>
    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }
} 