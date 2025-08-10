using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class GetAllProductsQuery : IQuery<IEnumerable<ProductDto>>
    {
    }
} 