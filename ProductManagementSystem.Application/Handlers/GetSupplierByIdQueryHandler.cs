using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierDto?>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IMapper<Supplier, SupplierDto> _mapper;

        public GetSupplierByIdQueryHandler(
            ISupplierRepository supplierRepository,
            IMapper<Supplier, SupplierDto> mapper)
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
        }

        public async Task<SupplierDto?> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(request.Id);
            return supplier != null ? _mapper.MapToDto(supplier) : null;
        }
    }
} 