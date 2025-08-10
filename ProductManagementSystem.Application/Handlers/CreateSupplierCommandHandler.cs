using MediatR;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, SupplierDto>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper<Supplier, SupplierDto> _mapper;

        public CreateSupplierCommandHandler(
            ISupplierRepository supplierRepository,
            IUnitOfWork unitOfWork,
            IMapper<Supplier, SupplierDto> mapper)
        {
            _supplierRepository = supplierRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SupplierDto> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = new Supplier
            {
                Name = request.Name
            };

            var createdSupplier = await _supplierRepository.AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.MapToDto(createdSupplier);
        }
    }
} 