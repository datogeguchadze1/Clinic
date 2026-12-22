using Clinic.Extensions;

namespace Clinic.Features.MedicalServices.DeleteMedicalService
{
    public sealed class DeleteMedicalServiceEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
            app.MapDelete("{medicalServiceId:guid}", async (Guid medicalServiceId, DeleteMedicalServiceHandler handler) =>
            {
                var result = await handler.HandleAsync(medicalServiceId);

                return result.ToNoContent();
            });
    }
}