using HIS.Infrastructure.Common.Persistence;
using HIS.Patients.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Patients.Infrastructure.Persistence;

internal sealed class PatientsModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasOne(p => p.IdentityType)
                  .WithMany()
                  .HasForeignKey(p => p.IdentityTypeLookupId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Gender)
                  .WithMany()
                  .HasForeignKey(p => p.GenderLookupId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Nationality)
                  .WithMany()
                  .HasForeignKey(p => p.NationalityLookupId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.MaritalStatus)
                  .WithMany()
                  .HasForeignKey(p => p.MaritalStatusLookupId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.BloodGroup)
                  .WithMany()
                  .HasForeignKey(p => p.BloodGroupLookupId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PatientAddress>(entity =>
        {
            entity.HasOne(a => a.Patient)
                  .WithMany(p => p.Addresses)
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.Country)
                  .WithMany()
                  .HasForeignKey(a => a.CountryId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.City)
                  .WithMany()
                  .HasForeignKey(a => a.CityId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PatientContact>(entity =>
        {
            entity.HasOne(c => c.Patient)
                  .WithMany(p => p.Contacts)
                  .HasForeignKey(c => c.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(c => c.Relationship)
                  .WithMany()
                  .HasForeignKey(c => c.RelationshipId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PatientAttachment>(entity =>
        {
            entity.HasOne(a => a.Patient)
                  .WithMany(p => p.Attachments)
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(a => a.AttachmentType)
                  .WithMany()
                  .HasForeignKey(a => a.AttachmentTypeId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PatientInsurance>(entity =>
        {
            entity.HasOne(i => i.Patient)
                  .WithMany(p => p.Insurances)
                  .HasForeignKey(i => i.PatientId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(i => i.InsuranceCompany)
                  .WithMany()
                  .HasForeignKey(i => i.InsuranceCompanyId)
                  .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
