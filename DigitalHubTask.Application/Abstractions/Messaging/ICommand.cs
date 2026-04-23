using DigitalHubTask.SharedKernel;
using MediatR;

namespace DigitalHubTask.Application.Abstractions.Messaging
{
    public interface ICommand : IRequest<Result>;

    public interface ICommand<TResponse> : IRequest<Result<TResponse>>;
}
