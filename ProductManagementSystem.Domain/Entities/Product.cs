using System.ComponentModel.DataAnnotations;
using ProductManagementSystem.Domain.Enums;

namespace ProductManagementSystem.Domain.Entities
{
    /// <summary>
    /// Represents a product in the system
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Unique identifier for the product
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the product
        /// </summary>
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Unit of measurement for the product quantity
        /// </summary>
        [Required(ErrorMessage = "Quantity per unit is required")]
        public QuantityPerUnit QuantityPerUnit { get; set; }

        /// <summary>
        /// Minimum units to maintain in stock
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Reorder level must be non-negative")]
        public int ReorderLevel { get; set; }

        /// <summary>
        /// Foreign key to the supplier
        /// </summary>
        [Required(ErrorMessage = "Supplier is required")]
        public int SupplierId { get; set; }

        /// <summary>
        /// Price per unit
        /// </summary>
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Number of units currently in stock
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Units in stock must be non-negative")]
        public int UnitsInStock { get; set; }

        /// <summary>
        /// Number of units currently on order
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Units on order must be non-negative")]
        public int UnitsOnOrder { get; set; }

        /// <summary>
        /// Navigation property to the supplier
        /// </summary>
        public virtual Supplier Supplier { get; set; } = null!;

        /// <summary>
        /// Computed property to check if reorder is needed
        /// </summary>
        public bool NeedsReorder => UnitsInStock <= ReorderLevel;
    }
} 