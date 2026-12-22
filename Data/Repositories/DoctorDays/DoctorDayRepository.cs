using Clinic.Domain.DoctorDays;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Data.Repositories.DoctorDays;

public sealed class DoctorDayRepository(DataContext db) : IDoctorDayRepository
{
    public Task<DoctorDay?> GetAsync(Guid id) => db.DoctorDays
        .Include(d => d.Appointments)
        .FirstOrDefaultAsync(d => d.Id == id);

    public void Insert(DoctorDay doctorDay) => db.DoctorDays.Add(doctorDay);
}
