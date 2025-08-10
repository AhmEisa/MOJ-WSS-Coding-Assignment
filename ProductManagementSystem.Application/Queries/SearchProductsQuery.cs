using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class SearchProductsQuery : IQuery<IEnumerable<ProductDto>>
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
} 