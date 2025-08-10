using MediatR;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Handlers
{
    public class GetLargestSupplierQueryHandler : IRequestHandler<GetLargestSupplierQuery, SupplierDto?>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IMapper<Supplier, SupplierDto> _mapper;

        public GetLargestSupplierQueryHandler(
            ISupplierRepository supplierRepository,
            IMapper<Supplier, SupplierDto> mapper)
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
        }

        public async Task<SupplierDto?> Handle(GetLargestSupplierQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetLargestSupplierAsync();
            return supplier != null ? _mapper.MapToDto(supplier) : null;
        }
    }
} 