using System.Diagnostics;

namespace Clinic.Middlewares;

public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();
 
        await next(context);
 
        var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        
        logger.LogInformation("{Method} {Path} → {StatusCode} ({ElapsedMs:0.0} ms)",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, elapsedMs);
    }
}