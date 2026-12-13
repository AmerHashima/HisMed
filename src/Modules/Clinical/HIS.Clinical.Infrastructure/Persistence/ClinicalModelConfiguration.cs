using HIS.Clinical.Domain;
using HIS.Infrastructure.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HIS.Clinical.Infrastructure.Persistence;

internal sealed class ClinicalModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Encounter>(entity =>
        {
            entity.HasOne(e => e.Patient)
                  .WithMany()
                  .HasForeignKey(e => e.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Doctor)
                  .WithMany()
                  .HasForeignKey(e => e.DoctorId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Branch)
                  .WithMany()
                  .HasForeignKey(e => e.BranchId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Appointment)
                  .WithOne()
                  .HasForeignKey<Encounter>(e => e.AppointmentId);
        });

        modelBuilder.Entity<Diagnosis>();
        modelBuilder.Entity<Prescription>();
        modelBuilder.Entity<emr_icd110>();
    }
}
