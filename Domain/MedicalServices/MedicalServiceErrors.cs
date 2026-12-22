using Clinic.Domain.Results;

namespace Clinic.Domain.MedicalServices;

public static class MedicalServiceErrors
{
    public static readonly Error NameRequired =
        Error.Validation("MedicalService.NameRequired", "მომსახურების სახელი სავალდებულოა");

    public static readonly Error NameTooLong =
        Error.Validation("MedicalService.NameTooLong", "მომსახურების სახელი მაქსიმუმ 100 სიმბოლოა");

    public static readonly Error InvalidDuration =
        Error.Validation("MedicalService.InvalidDuration", "ხანგრძლივობა 5-დან 240 წუთამდეა");

    public static readonly Error InvalidDescriptionLength =
        Error.Validation("MedicalService.InvalidDescriptionLength", "აღწერა უნდა იყოს 6-დან 600 სიმბოლომდე");

    public static readonly Error NameTaken =
        Error.Conflict("MedicalService.NameTaken", "ამ სახელით მომსახურება უკვე არსებობს");

    public static readonly Error InUse =
        Error.Conflict("MedicalService.InUse", "მომსახურებაზე მიღების დღეებია გახსნილი და ვერ წაიშლება");

    public static readonly Error NotFound =
        Error.NotFound("MedicalService.NotFound", "მომსახურება ვერ მოიძებნა");
}
