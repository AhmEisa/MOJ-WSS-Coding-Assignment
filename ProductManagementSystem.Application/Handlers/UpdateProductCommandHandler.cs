using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Domain.Enums;

namespace ProductManagementSystem.Application.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Product, ProductDto> _mapper;

        public UpdateProductCommandHandler(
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

        public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existingProduct = await _productRepository.GetByIdAsync(request.Id);
            if (existingProduct == null)
            {
                throw new InvalidOperationException($"Product with ID {request.Id} not found.");
            }

            existingProduct.Name = request.Name;
            existingProduct.QuantityPerUnit = (ProductManagementSystem.Domain.Enums.QuantityPerUnit)request.QuantityPerUnit;
            existingProduct.ReorderLevel = request.ReorderLevel;
            existingProduct.SupplierId = request.SupplierId;
            existingProduct.UnitPrice = request.UnitPrice;
            existingProduct.UnitsInStock = request.UnitsInStock;
            existingProduct.UnitsOnOrder = request.UnitsOnOrder;

            var updatedProduct = await _productRepository.UpdateAsync(existingProduct);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.MapToDto(updatedProduct);
        }
    }
} 