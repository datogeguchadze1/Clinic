namespace Clinic.Features.MedicalServices.CreateMedicalService
{
    public sealed record CreateMedicalServiceRequest(
      string Name,
      string? Description,
      int DurationMinutes
  );
}
