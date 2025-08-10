using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetStatisticsQueryHandler : IRequestHandler<GetStatisticsQuery, StatisticsDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IMapper<Product, ProductDto> _productMapper;
        private readonly IMapper<Supplier, SupplierDto> _supplierMapper;

        public GetStatisticsQueryHandler(
            IProductRepository productRepository,
            ISupplierRepository supplierRepository,
            IMapper<Product, ProductDto> productMapper,
            IMapper<Supplier, SupplierDto> supplierMapper)
        {
            _productRepository = productRepository;
            _supplierRepository = supplierRepository;
            _productMapper = productMapper;
            _supplierMapper = supplierMapper;
        }

        public async Task<StatisticsDto> Handle(GetStatisticsQuery request, CancellationToken cancellationToken)
        {
            var totalProducts = await _productRepository.GetCountAsync();
            var totalSuppliers = await _supplierRepository.GetCountAsync();
            var productsNeedingReorder = await _productRepository.GetProductsNeedingReorderAsync();
            var largestSupplier = await _supplierRepository.GetLargestSupplierAsync();
            var productWithMinimumOrders = await _productRepository.GetProductWithMinimumOrdersAsync();

            var productsNeedingReorderDtos = _productMapper.MapToDtoCollection(productsNeedingReorder);
            var productsNeedingReorderCount = productsNeedingReorder.Count();

            var largestSupplierDto = largestSupplier != null ? _supplierMapper.MapToDto(largestSupplier) : null;
            var largestSupplierProductCount = largestSupplier?.Products?.Count ?? 0;

            var productWithMinimumOrdersDto = productWithMinimumOrders != null ? _productMapper.MapToDto(productWithMinimumOrders) : null;

            return new StatisticsDto
            {
                TotalProducts = totalProducts,
                TotalSuppliers = totalSuppliers,
                ProductsNeedingReorder = productsNeedingReorderDtos,
                ProductsNeedingReorderCount = productsNeedingReorderCount,
                LargestSupplier = largestSupplierDto,
                LargestSupplierProductCount = largestSupplierProductCount,
                ProductWithMinimumOrders = productWithMinimumOrdersDto
            };
        }
    }
} 