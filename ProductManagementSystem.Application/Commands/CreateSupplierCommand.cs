using MediatR;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Commands
{
    public class CreateSupplierCommand : ICommand<SupplierDto>
    {
        public string Name { get; set; } = string.Empty;
    }
} 