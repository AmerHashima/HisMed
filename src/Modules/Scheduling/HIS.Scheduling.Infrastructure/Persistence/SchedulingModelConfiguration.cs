using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Domain;
using HIS.Scheduling.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Scheduling.Infrastructure.Persistence;

internal sealed class SchedulingModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasOne(a => a.Patient)
                  .WithMany()
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.Doctor)
                  .WithMany()
                  .HasForeignKey(a => a.DoctorId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.Branch)
                  .WithMany()
                  .HasForeignKey(a => a.BranchId)
                  .OnDelete(DeleteBehavior.NoAction);

            // Unused legacy column, kept so that the model matches the existing database.
            entity.Property<Guid?>("HospitalBranchOid");
            entity.HasOne<HospitalBranch>().WithMany().HasForeignKey("HospitalBranchOid");
        });

        // SQL Server rejects multiple cascade paths (AppLookupDetail -> DoctorSchedules -> DoctorScheduleDetail
        // and AppLookupDetail -> DoctorScheduleDetail), so lookup/branch/specialty FKs must not cascade.
        modelBuilder.Entity<DoctorScheduleMaster>(entity =>
        {
            entity.HasOne(s => s.Status)
                  .WithMany()
                  .HasForeignKey(s => s.StatusId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(s => s.Branch)
                  .WithMany()
                  .HasForeignKey(s => s.BranchId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(s => s.Specialty)
                  .WithMany()
                  .HasForeignKey(s => s.SpecialtyId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<DoctorScheduleDetail>(entity =>
        {
            entity.HasOne(d => d.DayOfweek)
                  .WithMany()
                  .HasForeignKey(d => d.DayOfWeekId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<DoctorScheduleException>();
        modelBuilder.Entity<DoctorTimeSlot>();
    }
}
