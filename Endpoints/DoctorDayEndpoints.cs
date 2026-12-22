using Clinic.Features.DoctorDays.BookAppointment;
using Clinic.Features.DoctorDays.CreateDoctorDay;

namespace Clinic.Endpoints
{
    public static class DoctorDayEndpoints
    {
        public static void AddDoctorDayHandlers(this IServiceCollection services)
        {
            services.AddScoped<CreateDoctorDayHandler>();
            services.AddScoped<BookAppointmentHandler>();
        }

        public static void MapDoctorDayEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/doctor-days").WithTags("DoctorDays");

            CreateDoctorDayEndpoint.Map(group);
            BookAppointmentEndpoint.Map(group);
        }
    }
}
