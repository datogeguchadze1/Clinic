using Clinic.Domain.Results;
using System.Net.Mail;

namespace Clinic.Domain.Users;

public sealed record Email
{
    public const int MaxLength = 200;

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Result<Email> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result<Email>.Failure(UserErrors.EmailRequired);

        var value = input.Trim().ToLowerInvariant();

        if (value.Length > MaxLength || !MailAddress.TryCreate(value, out var address) || address.Address != value)
            return Result<Email>.Failure(UserErrors.InvalidEmail);

        return Result<Email>.Success(new Email(value));
    }

    public static Email FromDatabase(string value) => new Email(value);

    public override string ToString() => Value;
};