namespace Clinic.Features.MedicalServices.GetMedicalServices
{
    public sealed record GetMedicalServiceResponse(
    Guid Id,
    string Name,
    int DurationMinutes
    );
}
