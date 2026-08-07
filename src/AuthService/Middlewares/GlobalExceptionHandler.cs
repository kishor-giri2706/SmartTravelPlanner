using AuthService.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = new ProblemDetails();

        switch (exception)
        {
            case ValidationException validationException:

                problemDetails.Status = StatusCodes.Status400BadRequest;

                problemDetails.Title = "Validation failed";

                problemDetails.Detail = string.Join(
                    ", ",
                    validationException.Errors
                        .Select(x => x.ErrorMessage));

                break;

            case ConflictException:

                problemDetails.Status = StatusCodes.Status409Conflict;

                problemDetails.Title = "Conflict";
                problemDetails.Detail = exception.Message;

                break;

            default:

                _logger.LogError(
                    exception,
                    "An unhandled exception occurred.");

                problemDetails.Status = StatusCodes.Status500InternalServerError;

                problemDetails.Title = "Internal server error";

                problemDetails.Detail = "An unexpected error occurred.";

                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}