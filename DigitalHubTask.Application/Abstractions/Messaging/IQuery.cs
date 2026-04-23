using DigitalHubTask.SharedKernel;
using MediatR;

namespace DigitalHubTask.Application.Abstractions.Messaging
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
}
