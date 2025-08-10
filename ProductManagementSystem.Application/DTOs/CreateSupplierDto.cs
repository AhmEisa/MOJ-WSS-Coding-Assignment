using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Application.DTOs
{
    public class CreateSupplierDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
} 