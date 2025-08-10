using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Product, ProductDto> _mapper;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IMapper<Product, ProductDto> mapper)
        {
            _productRepository = productRepository;
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Name,
                QuantityPerUnit = (ProductManagementSystem.Domain.Enums.QuantityPerUnit)request.QuantityPerUnit,
                ReorderLevel = request.ReorderLevel,
                SupplierId = request.SupplierId,
                UnitPrice = request.UnitPrice,
                UnitsInStock = request.UnitsInStock,
                UnitsOnOrder = request.UnitsOnOrder
            };

            var createdProduct = await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.MapToDto(createdProduct);
        }
    }
} 