using MediatR;

namespace ProductManagementSystem.Application.Commands
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
} 