using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Api.Middleware;

// Lecture 6: one place turns every exception into the right status code + ProblemDetails
public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            BadRequestException => (StatusCodes.Status400BadRequest, "Bad request"),          // <-- جديدة
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),             // <-- جديدة
            HttpRequestException => (502, "External service unavailable"),
            PaymentFailedException => (StatusCodes.Status400BadRequest, "Payment failed"),
            InvalidFileException => (400, "Invalid file"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")

        };

        // 500s are logged — and never leak details to the client
        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = exception is ValidationException
               or BadRequestException
               or ForbiddenException
               or NotFoundException
               or ConflictException
               or UnauthorizedException
               or InvalidFileException
               or HttpRequestException
               or PaymentFailedException
                 ? exception.Message : null
        };

        if (exception is ValidationException ve)
        {
            problem.Extensions["errors"] = ve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
        }

        return await problemDetails.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
