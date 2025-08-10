using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Commands
{
    public class UpdateSupplierCommand : ICommand<SupplierDto>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
} 