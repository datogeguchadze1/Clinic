using Clinic.Extensions;

namespace Clinic.Features.MedicalServices.UpdateMedicalService
{
    public sealed class UpdateMedicalServiceEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) => app.MapPut("{medicalServiceId:guid}", Handle);

        private static async Task<IResult> Handle(Guid medicalServiceId, UpdateMedicalServiceRequest req, UpdateMedicalServiceHandler handler)
        {
            var result = await handler.HandleAsync(medicalServiceId, req);

            return result.ToNoContent();
        }
    }
}