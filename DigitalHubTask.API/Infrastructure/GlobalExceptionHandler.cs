using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DigitalHubTask.API.Infrastructure
{
    internal sealed class GlobalExceptionHandler() : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var defaultProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
                Title = "Server Failure",
                Detail = exception.ToString() ?? "Unexpected Error Occured!" // TODO : better remove in production
            };

            httpContext.Response.StatusCode = defaultProblemDetails.Status.Value;

            await httpContext.Response.WriteAsJsonAsync(defaultProblemDetails, cancellationToken);

            return true;
        }
    }
}
