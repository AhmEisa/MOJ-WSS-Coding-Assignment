using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Queries
{
    public class GetSupplierByIdQuery : IQuery<SupplierDto?>
    {
        public int Id { get; set; }
    }
} 