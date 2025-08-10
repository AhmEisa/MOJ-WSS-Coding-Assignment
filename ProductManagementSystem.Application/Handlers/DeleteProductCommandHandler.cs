using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Repositories;

namespace ProductManagementSystem.Application.Handlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductCommandHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            // Check if product exists
            var product = await _productRepository.GetByIdAsync(request.Id);
            if (product == null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            // Delete product
            var result = await _productRepository.DeleteAsync(request.Id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }
    }
} 