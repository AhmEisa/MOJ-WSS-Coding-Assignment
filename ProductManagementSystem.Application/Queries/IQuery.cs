using MediatR;

namespace ProductManagementSystem.Application.Queries
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
} 