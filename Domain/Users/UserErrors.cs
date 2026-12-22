using Clinic.Domain.Results;

namespace Clinic.Domain.Users;

public static class UserErrors
{
    public static readonly Error EmailRequired =
        Error.Validation("User.EmailRequired", "ელ. ფოსტა სავალდებულოა");

    public static readonly Error InvalidEmail =
        Error.Validation("User.InvalidEmail", "ელ. ფოსტას არასწორი ფორმატი აქვს");

    public static readonly Error NotFound =
        Error.NotFound("User.NotFound", "მომხმარებელი ვერ მოიძებნა");
}
