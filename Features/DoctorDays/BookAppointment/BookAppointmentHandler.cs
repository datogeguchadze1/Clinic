using Clinic.Data;
using Clinic.Data.Repositories.DoctorDays;
using Clinic.Domain.Common.Time;
using Clinic.Domain.DoctorDays;
using Clinic.Domain.Results;
using Clinic.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Features.DoctorDays.BookAppointment;

public sealed class BookAppointmentHandler(
    DataContext db,
    IDoctorDayRepository doctorDayRepository,
    ILogger<BookAppointmentHandler> logger)
{
    public async Task<Result> HandleAsync(Guid doctorDayId, BookAppointmentRequest req)
    {
        var doctorDay = await doctorDayRepository.GetAsync(doctorDayId);

        if (doctorDay is null) return Result.Failure(DoctorDayErrors.NotFound);

        var patient = await db.Users.FindAsync(req.PatientId);

        if (patient is null) return Result.Failure(UserErrors.NotFound);

        if (patient.Role != UserRole.Patient) return Result.Failure(DoctorDayErrors.NotAPatient);

        var result = doctorDay.Book(patient.Id, ClinicClock.Now);

        if (result.IsFailure)
        {
            logger.LogWarning(
                "ჩაწერა უარყოფილია: {ErrorCode} · მიღების დღე {DoctorDayId}, პაციენტი {PatientId}",
                result.Error.Code, doctorDayId, patient.Id
            );

            return result;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "მიღების დღე {DoctorDayId} ამასობაში შეიცვალა", doctorDayId);
            return Result.Failure(DoctorDayErrors.ChangedMeanwhile);
        }

        return Result.Success();
    }
}
