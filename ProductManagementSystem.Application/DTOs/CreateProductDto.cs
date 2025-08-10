using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Application.DTOs
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int QuantityPerUnit { get; set; }

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Range(0, int.MaxValue)]
        public int UnitsInStock { get; set; }

        [Range(0, int.MaxValue)]
        public int UnitsOnOrder { get; set; }
    }
} 