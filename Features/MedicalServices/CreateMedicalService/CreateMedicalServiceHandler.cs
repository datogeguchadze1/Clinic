using Clinic.Data;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.MedicalServices.CreateMedicalService
{
    public sealed class CreateMedicalServiceHandler(DataContext db)
    {
        public async Task<Result<Guid>> HandleAsync(CreateMedicalServiceRequest req)
        {
            var result = MedicalService.Create(req.Name, req.Description, req.DurationMinutes);

            if (result.IsFailure) return Result<Guid>.Failure(result.Error);

            var service = result.Value!;

            if (await db.MedicalServices.AnyAsync(c => c.Name == service.Name))
                return Result<Guid>.Failure(MedicalServiceErrors.NameTaken);

            db.MedicalServices.Add(service);
            await db.SaveChangesAsync();

            return Result<Guid>.Success(service.Id);
        }
    }
}