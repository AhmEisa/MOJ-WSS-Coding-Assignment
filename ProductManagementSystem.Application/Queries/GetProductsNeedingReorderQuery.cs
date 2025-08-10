using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class GetProductsNeedingReorderQuery : IQuery<IEnumerable<ProductDto>>
    {
    }
} 