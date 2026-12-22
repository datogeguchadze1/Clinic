using Clinic.Domain.Common.Entities;
using Clinic.Domain.Results;

namespace Clinic.Domain.Users;

public sealed class User : Aggregate
{
    public string Fullname { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }
    public Email Email { get; private set; } = null!;

    private User()
    {
    }

    private User(string fullname, Email email, string passwordHash, UserRole role)
    {
        Email = email;
        Fullname = fullname.Trim();
        PasswordHash = passwordHash;
        Role = role;
    }

    public static Result<User> Create(string fullname, Email email, string passwordHash, UserRole role)
    {
        return Result<User>.Success(new User(fullname, email, passwordHash, role));
    }
}
