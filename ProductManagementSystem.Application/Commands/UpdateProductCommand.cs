using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Commands
{
    public class UpdateProductCommand : ICommand<ProductDto>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int QuantityPerUnit { get; set; }
        public int ReorderLevel { get; set; }
        public int SupplierId { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public int UnitsOnOrder { get; set; }
    }
} 