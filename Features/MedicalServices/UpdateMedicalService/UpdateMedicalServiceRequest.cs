namespace Clinic.Features.MedicalServices.UpdateMedicalService
{
    public record UpdateMedicalServiceRequest(
     string Name,
     string? Description,
     int DurationMinutes
    );
}
