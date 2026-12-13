using HIS.Identity.Domain;
using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Domain;
using HIS.Practitioners.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Practitioners.Infrastructure.Persistence;

internal sealed class PractitionersModelConfiguration : IModuleModelConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasOne(d => d.User)
                  .WithMany()
                  .HasForeignKey(d => d.UserId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Gender)
                  .WithMany()
                  .HasForeignKey(d => d.GenderId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.LicenseType)
                  .WithMany()
                  .HasForeignKey(d => d.LicenseTypeId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Specialty)
                  .WithMany()
                  .HasForeignKey(d => d.SpecialtyId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.SubSpecialty)
                  .WithMany()
                  .HasForeignKey(d => d.SubSpecialtyId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Department)
                  .WithMany()
                  .HasForeignKey(d => d.DepartmentId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Branch)
                  .WithMany()
                  .HasForeignKey(d => d.BranchId)
                  .OnDelete(DeleteBehavior.NoAction);

            // Unused legacy columns, kept so that the model matches the existing database.
            entity.Property<Guid?>("HospitalBranchOid");
            entity.HasOne<HospitalBranch>().WithMany().HasForeignKey("HospitalBranchOid");
            entity.Property<Guid?>("SpecialtyOid");
            entity.HasOne<Specialty>().WithMany().HasForeignKey("SpecialtyOid");
        });

        modelBuilder.Entity<DoctorBranch>(entity =>
        {
            entity.HasOne(db => db.Doctor)
                  .WithMany(d => d.DoctorBranches)
                  .HasForeignKey(db => db.DoctorId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(db => db.Branch)
                  .WithMany()
                  .HasForeignKey(db => db.BranchId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<DoctorAttachment>(entity =>
        {
            entity.HasOne(da => da.Doctor)
                  .WithMany(d => d.DoctorAttachments)
                  .HasForeignKey(da => da.DoctorId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(da => da.AttachmentType)
                  .WithMany()
                  .HasForeignKey(da => da.AttachmentTypeId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<SystemUser>(entity =>
        {
            // Unused legacy column, kept so that the model matches the existing database.
            entity.Property<Guid?>("DoctorProfileOid");
            entity.HasOne<Doctor>().WithMany().HasForeignKey("DoctorProfileOid");
        });
    }
}
