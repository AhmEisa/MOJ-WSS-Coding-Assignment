using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper<Product, ProductDto> _mapper;

        public SearchProductsQueryHandler(
            IProductRepository productRepository,
            IMapper<Product, ProductDto> mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.SearchProductsAsync(request.SearchTerm);
            return _mapper.MapToDtoCollection(products);
        }
    }
} 