namespace Clinic.Domain.Results;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Failure
}

public record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new("", "", ErrorType.Failure);

    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; private init; }

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);

    public static Error Validation(IReadOnlyDictionary<string, Error> errors)
    {
        var error = errors.Count == 1
            ? errors.Values.First()
            : Validation("Validation.Failed", "ერთი ან რამდენიმე ველი არასწორადაა შევსებული");

        return error with { FieldErrors = errors.ToDictionary(e => e.Key, e => new[] { e.Value.Message }) };
    }
}
