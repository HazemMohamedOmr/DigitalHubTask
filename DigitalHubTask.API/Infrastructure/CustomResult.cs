using DigitalHubTask.SharedKernel;
using Microsoft.AspNetCore.Mvc;

namespace DigitalHubTask.API.Infrastructure
{
    public static class CustomResults
    {
        public static IActionResult Problem(Result result)
        {
            return CreateProblemResult(result);
        }

        public static ActionResult<T> Problem<T>(Result<T> result)
        {
            return CreateProblemResult(result);
        }
        public static ActionResult ProblemNonGeneric(Result result)
        {
            return CreateProblemResult(result);
        }

        private static ObjectResult CreateProblemResult(Result result)
        {
            if (result.IsSuccess)
            {
                throw new InvalidOperationException();
            }

            var problemDetails = new ProblemDetails
            {
                Title = GetTitle(result.Error),
                Detail = GetDetail(result.Error),
                Type = GetType(result.Error.Type),
                Status = GetStatusCode(result.Error.Type),
                Extensions = GetErrors(result) ?? new Dictionary<string, object?>()
            };

            return new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status
            };

            static string GetTitle(Error error) =>
                error.Type switch
                {
                    ErrorType.Validation => "Validation Error",
                    ErrorType.Problem => !string.IsNullOrWhiteSpace(error.Title) ? error.Title : "Bad Request",
                    ErrorType.NotFound => "Not Found",
                    ErrorType.Conflict => "Conflict",
                    ErrorType.Unauthorized => "Unauthorized",
                    ErrorType.Forbidden => "Forbidden",
                    _ => "Server failure"
                };

            static string GetDetail(Error error) =>
                error.Type switch
                {
                    ErrorType.Validation => error.Description,
                    ErrorType.Problem => error.Description,
                    ErrorType.NotFound => error.Description,
                    ErrorType.Conflict => error.Description,
                    ErrorType.Unauthorized => error.Description,
                    ErrorType.Forbidden => error.Description,
                    _ => error.Description //TODO: Remove on Production
                                           //_ => "An unexpected error occurred"
                };

            static string GetType(ErrorType errorType) =>
                errorType switch
                {
                    ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    ErrorType.Problem => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                    ErrorType.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
                    ErrorType.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                    _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
                };

            static int GetStatusCode(ErrorType errorType) =>
                errorType switch
                {
                    ErrorType.Validation => StatusCodes.Status400BadRequest,
                    ErrorType.Problem => StatusCodes.Status400BadRequest,
                    ErrorType.NotFound => StatusCodes.Status404NotFound,
                    ErrorType.Conflict => StatusCodes.Status409Conflict,
                    ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                    ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status500InternalServerError
                };

            static Dictionary<string, object?>? GetErrors(Result result)
            {
                if (result.Error is ValidationError validationError)
                {
                    return new Dictionary<string, object?>
                        {
                            { "errors", validationError.Errors }
                        };
                }

                if (result.Error.Errors is null)
                {
                    return null;
                }

                return new Dictionary<string, object?>
                    {
                        { "errors", result.Error.Errors }
                    };
            }
        }
    }
}
