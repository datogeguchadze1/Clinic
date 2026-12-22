namespace Clinic.Domain.Common.Time;

// მიღების საათები თბილისის დროითაა, ამიტომ „ახლაც“ თბილისის დროით გვჭირდება
public static class ClinicClock
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tbilisi");

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone);
}
