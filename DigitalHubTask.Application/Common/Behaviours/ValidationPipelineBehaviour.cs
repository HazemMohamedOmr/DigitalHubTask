using DigitalHubTask.SharedKernel;
using DigitalHubTask.Application.Common.Exceptions;
using FluentValidation;
using MediatR;

namespace DigitalHubTask.Application.Common.Behaviours
{
    internal sealed class ValidationPipelineBehaviour<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);
                var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));
                Console.WriteLine(validationResults.SelectMany(r => r.Errors).ToList());
                var failures = validationResults
                    .Where(r => r.Errors.Any())
                    .SelectMany(r => r.Errors)
                    .Select(r => new BaseValidationError()
                    {
                        PropertyMessage = r.CustomState is not null ? r.CustomState.ToString() : r.PropertyName,
                        ErrorMessage = r.ErrorMessage
                    })
                    .ToList();

                if (failures.Any())
                    throw new ValidationExceptionCustom(failures);
            }
            return await next();
        }
    }

}
