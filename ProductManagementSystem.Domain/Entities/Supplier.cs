using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Domain.Entities
{
    /// <summary>
    /// Represents a supplier in the system
    /// </summary>
    public class Supplier
    {
        /// <summary>
        /// Unique identifier for the supplier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the supplier
        /// </summary>
        [Required(ErrorMessage = "Supplier name is required")]
        [StringLength(100, ErrorMessage = "Supplier name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property for products supplied by this supplier
        /// </summary>
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
} 