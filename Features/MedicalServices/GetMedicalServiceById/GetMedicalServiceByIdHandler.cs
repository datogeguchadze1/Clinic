using Clinic.Data;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Results;

namespace Clinic.Features.MedicalServices.GetMedicalServiceById
{
    public sealed class GetMedicalServiceByIdHandler(DataContext db)
    {
        public async Task<Result<GetMedicalServiceByIdResponse>> HandleAsync(Guid medicalServiceId)
        {
            var service = await db.MedicalServices.FindAsync(medicalServiceId);

            if (service is null) return Result<GetMedicalServiceByIdResponse>.Failure(MedicalServiceErrors.NotFound);

            return Result<GetMedicalServiceByIdResponse>.Success(new GetMedicalServiceByIdResponse(
                service.Id,
                service.Name,
                service.Description,
                service.DurationMinutes,
                service.CreatedAt
            ));
        }
    }
}