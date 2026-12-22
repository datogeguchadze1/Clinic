using Clinic.Extensions;

namespace Clinic.Features.DoctorDays.BookAppointment;

public sealed class BookAppointmentEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/{doctorDayId:guid}/appointments",
            async (Guid doctorDayId, BookAppointmentRequest req, BookAppointmentHandler handler) =>
            {
                var result = await handler.HandleAsync(doctorDayId, req);

                return result.ToNoContent();
            });
    }
}
