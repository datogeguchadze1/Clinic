namespace Clinic.Features.DoctorDays.CreateDoctorDay;

public sealed record CreateDoctorDayRequest(
    Guid MedicalServiceId,
    Guid DoctorId,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string Room,
    int Capacity
);
