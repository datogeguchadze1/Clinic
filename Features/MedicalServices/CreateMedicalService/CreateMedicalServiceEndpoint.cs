using Clinic.Extensions;

namespace Clinic.Features.MedicalServices.CreateMedicalService
{
    public sealed class CreateMedicalServiceEndpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("/", async (CreateMedicalServiceRequest req, CreateMedicalServiceHandler handler) =>
            {
                var result = await handler.HandleAsync(req);

                return result.ToCreated(id => $"/api/medical-services/{id}");
            });
        }
    }
}