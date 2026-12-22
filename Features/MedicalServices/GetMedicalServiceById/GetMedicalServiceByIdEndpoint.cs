using Clinic.Extensions;

namespace Clinic.Features.MedicalServices.GetMedicalServiceById
{
    public sealed class GetMedicalServiceByIdEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
            app.MapGet("{medicalServiceId:guid}", async (Guid medicalServiceId, GetMedicalServiceByIdHandler handler) =>
            {
                var result = await handler.HandleAsync(medicalServiceId);

                return result.ToOk();
            });
    }
}