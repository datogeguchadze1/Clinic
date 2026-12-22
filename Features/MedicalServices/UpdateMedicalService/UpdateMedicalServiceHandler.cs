using Clinic.Data;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.MedicalServices.UpdateMedicalService
{
    public sealed class UpdateMedicalServiceHandler(DataContext db)
    {
        public async Task<Result> HandleAsync(Guid medicalServiceId, UpdateMedicalServiceRequest req)
        {
            var service = await db.MedicalServices.FindAsync(medicalServiceId);
            if (service is null) return Result.Failure(MedicalServiceErrors.NotFound);

            var result = service.Update(req.Name, req.Description, req.DurationMinutes);
            if (result.IsFailure) return result;

            if (await db.MedicalServices.AnyAsync(c => c.Name == service.Name && c.Id != medicalServiceId))
                return Result.Failure(MedicalServiceErrors.NameTaken);

            await db.SaveChangesAsync();

            return Result.Success();
        }
    }
}