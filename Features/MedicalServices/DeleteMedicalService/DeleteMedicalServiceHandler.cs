using Clinic.Data;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.MedicalServices.DeleteMedicalService
{
    public sealed class DeleteMedicalServiceHandler(DataContext db)
    {
        public async Task<Result> HandleAsync(Guid medicalServiceId)
        {
            var service = await db.MedicalServices.FindAsync(medicalServiceId);
            if (service is null) return Result.Failure(MedicalServiceErrors.NotFound);

            if (await db.DoctorDays.AnyAsync(d => d.MedicalServiceId == medicalServiceId))
                return Result.Failure(MedicalServiceErrors.InUse);

            db.MedicalServices.Remove(service);
            await db.SaveChangesAsync();

            return Result.Success();
        }
    }
}