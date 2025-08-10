using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class GetAllSuppliersQuery : IQuery<IEnumerable<SupplierDto>>
    {
    }
} 