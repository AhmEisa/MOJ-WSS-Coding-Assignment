using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetProductsNeedingReorderQueryHandler : IRequestHandler<GetProductsNeedingReorderQuery, IEnumerable<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper<Product, ProductDto> _mapper;

        public GetProductsNeedingReorderQueryHandler(
            IProductRepository productRepository,
            IMapper<Product, ProductDto> mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> Handle(GetProductsNeedingReorderQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetProductsNeedingReorderAsync();
            return _mapper.MapToDtoCollection(products);
        }
    }
} 