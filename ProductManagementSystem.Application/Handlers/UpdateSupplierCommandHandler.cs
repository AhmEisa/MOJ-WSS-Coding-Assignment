using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, SupplierDto>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Supplier, SupplierDto> _mapper;

        public UpdateSupplierCommandHandler(
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IMapper<Supplier, SupplierDto> mapper)
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<SupplierDto> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var existingSupplier = await _supplierRepository.GetByIdAsync(request.Id);
            if (existingSupplier == null)
            {
                throw new InvalidOperationException($"Supplier with ID {request.Id} not found.");
            }

            existingSupplier.Name = request.Name;
            var updatedSupplier = await _supplierRepository.UpdateAsync(existingSupplier);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.MapToDto(updatedSupplier);
        }
    }
} 