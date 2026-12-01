using Beneficiarios.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Beneficiarios.Api.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            context.Abort();
        }
        catch (Exception exception)
        {
            ProblemDetails problem = exception switch
            {
                BusinessValidationException validation => new ValidationProblemDetails(validation.Errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Revisa los datos ingresados."
                },
                NotFoundException => new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "El beneficiario solicitado no existe."
                },
                SqlException sql when sql.Number is 2601 or 2627 => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Ya existe un beneficiario con ese tipo y número de documento."
                },
                _ => new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Ocurrió un error en el servidor. Inténtalo nuevamente."
                }
            };
            if (problem.Status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Error inesperado. Identificador {TraceId}", context.TraceIdentifier);
            problem.Instance = context.Request.Path;
            problem.Extensions["traceId"] = context.TraceIdentifier;
            context.Response.StatusCode = problem.Status!.Value;
            await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null,
                contentType: "application/problem+json", cancellationToken: context.RequestAborted);
        }
    }
}
