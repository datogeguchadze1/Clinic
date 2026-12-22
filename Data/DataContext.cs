using Clinic.Domain.DoctorDays;
using Clinic.Domain.MedicalServices;
using Clinic.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Data;

public sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<MedicalService> MedicalServices { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<DoctorDay> DoctorDays { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MedicalService>(service =>
        {
            service.Property(s => s.Name).HasMaxLength(MedicalService.NameMaxLength);
            service.HasIndex(s => s.Name).IsUnique();
        });

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email)
                .HasConversion(email => email.Value, value => Email.FromDatabase(value))
                .HasMaxLength(Email.MaxLength);

            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<DoctorDay>(day =>
        {
            day.Property(d => d.Room).HasMaxLength(DoctorDay.RoomMaxLength);

            day.Property(d => d.Version).IsRowVersion();

            // ერთ ექიმს ერთ თარიღზე ერთი მიღების დღე აქვს
            day.HasIndex(d => new { d.DoctorId, d.Date }).IsUnique();

            // aggregate-ის გარეთ: მომსახურება და ექიმი — Restrict
            day.HasOne<MedicalService>().WithMany()
                .HasForeignKey(d => d.MedicalServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            day.HasOne<User>().WithMany()
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // aggregate-ის შიგნით: დღე იშლება → ჩაწერებიც — Cascade
            day.HasMany(d => d.Appointments).WithOne()
                .HasForeignKey(a => a.DoctorDayId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Appointment>(appointment =>
        {
            // Id-ს entity თვითონ ქმნის: EF-მა ახალი ჩაწერა „არსებულად“ არ ჩათვალოს
            appointment.Property(a => a.Id).ValueGeneratedNever();

            appointment.HasOne<User>().WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
