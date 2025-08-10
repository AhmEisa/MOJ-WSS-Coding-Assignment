using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Application.DTOs
{
    public class UpdateSupplierDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
} 