using Clinic.Domain.Results;

namespace Clinic.Domain.DoctorDays;

public static class DoctorDayErrors
{
    public static readonly Error RoomRequired =
        Error.Validation("DoctorDay.RoomRequired", "კაბინეტი სავალდებულოა");

    public static readonly Error RoomTooLong =
        Error.Validation("DoctorDay.RoomTooLong", "კაბინეტის სახელი მაქსიმუმ 50 სიმბოლოა");

    public static readonly Error InvalidHours =
        Error.Validation("DoctorDay.InvalidHours", "მიღების დასასრული დასაწყისზე გვიან უნდა იყოს");

    public static readonly Error StartInPast =
        Error.Validation("DoctorDay.StartInPast", "მიღების დღე წარსულში ვერ იქნება");

    public static readonly Error InvalidCapacity =
        Error.Validation("DoctorDay.InvalidCapacity",
            "ადგილების რაოდენობა დადებითი უნდა იყოს და მიღების საათებში უნდა ეტეოდეს");

    public static readonly Error NotADoctor =
        Error.Validation("DoctorDay.NotADoctor", "ეს მომხმარებელი ექიმი არ არის");

    public static readonly Error NotAPatient =
        Error.Validation("DoctorDay.NotAPatient", "ეს მომხმარებელი პაციენტი არ არის");

    public static readonly Error BookingClosed =
        Error.Validation("DoctorDay.BookingClosed", "ჩაწერა მიღებამდე 2 საათით ადრე იხურება");

    public static readonly Error AlreadyExists =
        Error.Conflict("DoctorDay.AlreadyExists", "ექიმს ამ თარიღზე მიღების დღე უკვე აქვს");

    public static readonly Error AlreadyBooked =
        Error.Conflict("DoctorDay.AlreadyBooked", "პაციენტი ამ დღეს ამ ექიმთან უკვე ჩაწერილია");

    public static readonly Error Full =
        Error.Conflict("DoctorDay.Full", "ამ დღეს თავისუფალი ადგილი აღარ არის");

    public static readonly Error ChangedMeanwhile =
        Error.Conflict("DoctorDay.ChangedMeanwhile", "მიღების დღე ამასობაში შეიცვალა, სცადე თავიდან");

    public static readonly Error NotFound =
        Error.NotFound("DoctorDay.NotFound", "მიღების დღე ვერ მოიძებნა");
}
