using Clinic.Domain.Common.Entities;
using Clinic.Domain.Results;

namespace Clinic.Domain.MedicalServices;

public sealed class MedicalService : Aggregate
{
    public const int NameMaxLength = 100;

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int DurationMinutes { get; private set; }

    private MedicalService()
    {
    }

    private MedicalService(string name, string? description, int durationMinutes)
    {
        Name = name.Trim();
        Description = description;
        DurationMinutes = durationMinutes;
    }

    public static Result<MedicalService> Create(string name, string? description, int durationMinutes)
    {
        var result = Validate(name, description, durationMinutes);

        if (result.IsFailure) return Result<MedicalService>.Failure(result.Error);

        var service = new MedicalService(name, description, durationMinutes);

        return Result<MedicalService>.Success(service);
    }

    public Result Update(string name, string? description, int durationMinutes)
    {
        var result = Validate(name, description, durationMinutes);

        if (result.IsFailure) return result;

        Name = name.Trim();
        Description = description;
        DurationMinutes = durationMinutes;
        MarkUpdated();

        return Result.Success();
    }

    private static Result Validate(string name, string? description, int durationMinutes)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(MedicalServiceErrors.NameRequired);

        if (name.Trim().Length > NameMaxLength)
            return Result.Failure(MedicalServiceErrors.NameTooLong);

        if (durationMinutes is < 5 or > 240)
            return Result.Failure(MedicalServiceErrors.InvalidDuration);

        if (!string.IsNullOrWhiteSpace(description) && description.Length is < 6 or > 600)
            return Result.Failure(MedicalServiceErrors.InvalidDescriptionLength);

        return Result.Success();
    }
}
