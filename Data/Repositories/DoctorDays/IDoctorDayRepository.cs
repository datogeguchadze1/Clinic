using Clinic.Domain.DoctorDays;

namespace Clinic.Data.Repositories.DoctorDays;

public interface IDoctorDayRepository
{
    Task<DoctorDay?> GetAsync(Guid id);
    void Insert(DoctorDay doctorDay);
}
