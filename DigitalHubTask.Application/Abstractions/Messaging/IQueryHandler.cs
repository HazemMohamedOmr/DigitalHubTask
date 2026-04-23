using DigitalHubTask.SharedKernel;
using MediatR;

namespace DigitalHubTask.Application.Abstractions.Messaging
{
    public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>> where TQuery : IQuery<TResponse>;
}
