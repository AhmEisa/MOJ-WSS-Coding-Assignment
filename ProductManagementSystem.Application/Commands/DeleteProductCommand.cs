using MediatR;

namespace ProductManagementSystem.Application.Commands
{
    public class DeleteProductCommand : ICommand<bool>
    {
        public int Id { get; set; }
    }
} 