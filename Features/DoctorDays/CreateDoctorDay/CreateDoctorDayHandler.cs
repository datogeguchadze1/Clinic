using Clinic.Data;
using Clinic.Data.Repositories.DoctorDays;
using Clinic.Domain.Common.Time;
using Clinic.Domain.DoctorDays;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Results;
using Clinic.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.DoctorDays.CreateDoctorDay;

public sealed class CreateDoctorDayHandler(DataContext db, IDoctorDayRepository doctorDayRepository)
{
    public async Task<Result<Guid>> HandleAsync(CreateDoctorDayRequest req)
    {
        var service = await db.MedicalServices.FindAsync(req.MedicalServiceId);

        if (service is null)
            return Result<Guid>.Failure(MedicalServiceErrors.NotFound);

        var doctor = await db.Users.FindAsync(req.DoctorId);

        if (doctor is null)
            return Result<Guid>.Failure(UserErrors.NotFound);

        if (doctor.Role != UserRole.Doctor)
            return Result<Guid>.Failure(DoctorDayErrors.NotADoctor);

        var result = DoctorDay.Create(service.Id, service.DurationMinutes, doctor.Id, req.Date,
            req.StartTime, req.EndTime, req.Room, req.Capacity, ClinicClock.Now);

        if (result.IsFailure) return Result<Guid>.Failure(result.Error);

        if (await db.DoctorDays.AnyAsync(d => d.DoctorId == doctor.Id && d.Date == req.Date))
            return Result<Guid>.Failure(DoctorDayErrors.AlreadyExists);

        var doctorDay = result.Value!;
        doctorDayRepository.Insert(doctorDay);

        await db.SaveChangesAsync();
        return Result<Guid>.Success(doctorDay.Id);
    }
}
