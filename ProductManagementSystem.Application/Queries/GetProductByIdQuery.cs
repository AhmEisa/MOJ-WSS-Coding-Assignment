using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class GetProductByIdQuery : IQuery<ProductDto?>
    {
        public int Id { get; set; }
    }
} 