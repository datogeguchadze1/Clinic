namespace Clinic.Features.MedicalServices.GetMedicalServiceById
{
    public sealed record GetMedicalServiceByIdResponse(
    Guid Id,
    string Name,
    string? Description,
    int DurationMinutes,
    DateTime CreatedAt
  );
}
