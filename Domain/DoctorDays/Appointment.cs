using Clinic.Domain.Common.Entities;

namespace Clinic.Domain.DoctorDays;

public sealed class Appointment : Entity
{
    public Guid PatientId { get; private set; }
    public Guid DoctorDayId { get; private set; }

    private Appointment()
    {
    }

    public Appointment(Guid doctorDayId, Guid patientId)
    {
        DoctorDayId = doctorDayId;
        PatientId = patientId;
    }
}
