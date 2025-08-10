using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper<Product, ProductDto> _mapper;

        public GetAllProductsQueryHandler(
            IProductRepository productRepository,
            IMapper<Product, ProductDto> mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync();
            return _mapper.MapToDtoCollection(products);
        }
    }
} 