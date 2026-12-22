using Clinic.Extensions;

namespace Clinic.Features.MedicalServices.GetMedicalServices
{
    public sealed class GetMedicalServicesEndpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapGet("/", async (GetMedicalServicesHandler handler) =>
            {
                var result = await handler.HandleAsync();

                return result.ToOk();
            });
        }
    }
}