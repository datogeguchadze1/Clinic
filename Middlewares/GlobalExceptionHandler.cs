using System.Diagnostics;
using Clinic.Domain.Results;
using Clinic.Extensions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Middlewares;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment)
    : IExceptionHandler
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    private static readonly Error ChangedMeanwhile =
        Error.Conflict("Database.ChangedMeanwhile", "ჩანაწერი ამასობაში შეიცვალა, სცადე თავიდან");

    private static readonly Error AlreadyExists =
        Error.Conflict("Database.AlreadyExists", "ასეთი ჩანაწერი უკვე არსებობს");

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            DbUpdateConcurrencyException => ChangedMeanwhile.ToProblem(),
            DbUpdateException
            {
                InnerException: SqlException { Number: UniqueIndexViolation or UniqueConstraintViolation }
            } => AlreadyExists.ToProblem(),
            BadHttpRequestException badRequest => Results.Problem(
                detail: "მოთხოვნის ფორმატი არასწორია",
                statusCode: badRequest.StatusCode),
            _ => null
        };

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        if (problem is not null)
        {
            logger.LogWarning(exception, "მოთხოვნა უარყოფილია: {Method} {Path} · traceId {TraceId}",
                context.Request.Method, context.Request.Path, traceId);
        }
        else
        {
            logger.LogError(exception, "დაუმუშავებელი შეცდომა: {Method} {Path} · traceId {TraceId}",
                context.Request.Method, context.Request.Path, traceId);

            problem = Results.Problem(
                detail: environment.IsDevelopment() ? exception.Message : null,
                statusCode: StatusCodes.Status500InternalServerError);
        }

        await problem.ExecuteAsync(context);

        return true;
    }
}
