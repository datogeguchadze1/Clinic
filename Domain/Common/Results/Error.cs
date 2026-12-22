namespace Clinic.Domain.Results;

public enum ErrorType
{
    Validation, // 400
    NotFound, // 404
    Conflict, // 409
    Failure // 500
}

public record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new("", "", ErrorType.Failure);

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
}