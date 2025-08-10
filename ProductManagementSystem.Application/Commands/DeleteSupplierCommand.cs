using MediatR;

namespace ProductManagementSystem.Application.Commands
{
    public class DeleteSupplierCommand : ICommand<bool>
    {
        public int Id { get; set; }
    }
} 