using Clinic.Domain.Common.Entities;
using Clinic.Domain.Results;

namespace Clinic.Domain.DoctorDays;

public sealed class DoctorDay : Aggregate
{
    public const int RoomMaxLength = 50;
    public const int BookingClosesHoursBefore = 2;

    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public string Room { get; private set; } = string.Empty;
    public int Capacity { get; private set; }

    public Guid MedicalServiceId { get; private set; }
    public Guid DoctorId { get; private set; }

    public byte[] Version { get; private set; } = [];

    private readonly List<Appointment> _appointments = new();
    public IReadOnlyList<Appointment> Appointments => _appointments;

    public int FreeSeats => Capacity - _appointments.Count;

    private DoctorDay()
    {
    }

    private DoctorDay(Guid medicalServiceId, Guid doctorId, DateOnly date, TimeOnly startTime, TimeOnly endTime,
        string room, int capacity)
    {
        MedicalServiceId = medicalServiceId;
        DoctorId = doctorId;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        Room = room.Trim();
        Capacity = capacity;
    }

    public static Result<DoctorDay> Create(Guid medicalServiceId, int visitMinutes, Guid doctorId, DateOnly date,
        TimeOnly startTime, TimeOnly endTime, string room, int capacity, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(room))
            return Result<DoctorDay>.Failure(DoctorDayErrors.RoomRequired);

        if (room.Trim().Length > RoomMaxLength)
            return Result<DoctorDay>.Failure(DoctorDayErrors.RoomTooLong);

        if (endTime <= startTime)
            return Result<DoctorDay>.Failure(DoctorDayErrors.InvalidHours);

        if (date.ToDateTime(startTime) < now)
            return Result<DoctorDay>.Failure(DoctorDayErrors.StartInPast);

        // მაგ. 10:00–14:00, თითო 30 წუთი → მაქსიმუმ 8 ადგილი
        var maxCapacity = (int)((endTime - startTime).TotalMinutes / visitMinutes);

        if (capacity < 1 || capacity > maxCapacity)
            return Result<DoctorDay>.Failure(DoctorDayErrors.InvalidCapacity);

        return Result<DoctorDay>.Success(
            new DoctorDay(medicalServiceId, doctorId, date, startTime, endTime, room, capacity));
    }

    public Result Book(Guid patientId, DateTime now)
    {
        if (now >= Date.ToDateTime(StartTime).AddHours(-BookingClosesHoursBefore))
            return Result.Failure(DoctorDayErrors.BookingClosed);

        if (_appointments.Any(a => a.PatientId == patientId))
            return Result.Failure(DoctorDayErrors.AlreadyBooked);

        if (FreeSeats == 0) return Result.Failure(DoctorDayErrors.Full);

        _appointments.Add(new Appointment(Id, patientId));

        // მშობელი row-ც უნდა შეიცვალოს, თორემ Version არ შემოწმდება და ბოლო ადგილს ორი პაციენტი დაიკავებს
        MarkUpdated();

        return Result.Success();
    }
}
