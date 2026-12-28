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
        var errors = new Dictionary<string, Error>();

        if (string.IsNullOrWhiteSpace(name))
            errors["name"] = MedicalServiceErrors.NameRequired;
        else if (name.Trim().Length > NameMaxLength)
            errors["name"] = MedicalServiceErrors.NameTooLong;

        if (durationMinutes is < 5 or > 240)
            errors["durationMinutes"] = MedicalServiceErrors.InvalidDuration;

        if (!string.IsNullOrWhiteSpace(description) && description.Length is < 6 or > 600)
            errors["description"] = MedicalServiceErrors.InvalidDescriptionLength;

        return errors.Count == 0 ? Result.Success() : Result.Failure(Error.Validation(errors));
    }
}
