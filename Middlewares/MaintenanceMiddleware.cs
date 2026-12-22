namespace Clinic.Middlewares;

public sealed class MaintenanceMiddleware(RequestDelegate next, IConfiguration config)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (config.GetValue<bool>("Maintenance:Enabled"))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.Headers.RetryAfter = "600";
            
            await context.Response.WriteAsJsonAsync(new
            {
                message = "მიმდინარეობს ტექნიკური სამუშაოები. სცადე 10 წუთში"
            });
            
            return;
        }
 
        await next(context);
    }
}