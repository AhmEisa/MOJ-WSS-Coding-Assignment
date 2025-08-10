using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetProductWithMinimumOrdersQueryHandler : IRequestHandler<GetProductWithMinimumOrdersQuery, ProductDto?>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper<Product, ProductDto> _mapper;

        public GetProductWithMinimumOrdersQueryHandler(
            IProductRepository productRepository,
            IMapper<Product, ProductDto> mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ProductDto?> Handle(GetProductWithMinimumOrdersQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductWithMinimumOrdersAsync();
            return product != null ? _mapper.MapToDto(product) : null;
        }
    }
} 