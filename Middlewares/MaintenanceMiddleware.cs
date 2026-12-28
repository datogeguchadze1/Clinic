namespace Clinic.Middlewares;

public sealed class MaintenanceMiddleware(RequestDelegate next, IConfiguration config)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (config.GetValue<bool>("Maintenance:Enabled"))
        {
            context.Response.Headers.RetryAfter = "600";

            var problem = Results.Problem(
                detail: "მიმდინარეობს ტექნიკური სამუშაოები. სცადე 10 წუთში",
                statusCode: StatusCodes.Status503ServiceUnavailable,
                extensions: new Dictionary<string, object?> { ["code"] = "Maintenance.Enabled" });

            await problem.ExecuteAsync(context);

            return;
        }
 
        await next(context);
    }
}