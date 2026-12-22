using Clinic.Data;
using Clinic.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.MedicalServices.GetMedicalServices
{
    public sealed class GetMedicalServicesHandler(DataContext db, ILogger<GetMedicalServicesHandler> logger)
    {
        public async Task<Result<List<GetMedicalServiceResponse>>> HandleAsync()
        {
            var services = await db.MedicalServices
                .OrderBy(c => c.Name)
                .Select(c => new GetMedicalServiceResponse(c.Id, c.Name, c.DurationMinutes))
                .ToListAsync();
            
            logger.LogInformation("Load medical services from database: {count}",  services.Count);
            
            return Result<List<GetMedicalServiceResponse>>.Success(services);
        }
    }
}