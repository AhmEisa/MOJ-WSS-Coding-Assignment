using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Repositories;

namespace ProductManagementSystem.Application.Handlers
{
    public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand, bool>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSupplierCommandHandler(
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork)
        {
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            // Check if supplier exists
            var supplier = await _supplierRepository.GetByIdAsync(request.Id);
            if (supplier == null)
            {
                throw new SupplierNotFoundException(request.Id);
            }

            // Delete supplier
            var result = await _supplierRepository.DeleteAsync(request.Id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }
    }
} 