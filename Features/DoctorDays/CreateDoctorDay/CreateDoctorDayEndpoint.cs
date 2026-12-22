using Clinic.Extensions;

namespace Clinic.Features.DoctorDays.CreateDoctorDay;

public sealed class CreateDoctorDayEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (CreateDoctorDayRequest req, CreateDoctorDayHandler handler) =>
        {
            var result = await handler.HandleAsync(req);

            return result.ToCreated(id => $"/api/doctor-days/{id}");
        });
    }
}
