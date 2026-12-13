using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Contracts;
using HIS.Scheduling.Application.Abstractions;
using HIS.Scheduling.Application.Appointments.Queries;
using HIS.Scheduling.Domain;
using Microsoft.EntityFrameworkCore;

namespace HIS.Scheduling.Infrastructure.Persistence.Repositories;

public class AppointmentRepository(HISDbContext context) : BaseRepository<Appointment>(context), IAppointmentRepository
{
    /// <summary>The filters are alternatives, as the API has always had them: patient, then doctor and day, then period.</summary>
    public async Task<IReadOnlyCollection<Appointment>> SearchAsync(
        GetAppointmentListQuery filter, BranchScope scope, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<Appointment>()
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .Include(a => a.Doctor).ThenInclude(d => d.Specialty)
            .Include(a => a.Branch)
            .Where(a => !a.IsDeleted)
            .Where(a => scope.All || a.BranchId == null || scope.BranchIds.Contains(a.BranchId.Value));

        if (filter.PatientId is { } patientId)
            query = query.Where(a => a.PatientId == patientId);
        else if (filter is { DoctorId: { } doctorId, Date: { } date })
            query = query.Where(a => a.DoctorId == doctorId && a.AppointmentDate >= date.Date && a.AppointmentDate < date.Date.AddDays(1));
        else if (filter is { StartDate: { } start, EndDate: { } end })
            query = query.Where(a => a.AppointmentDate >= start && a.AppointmentDate <= end);

        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(a => a.Status == filter.Status);

        query = filter.PatientId is null
            ? query.OrderBy(a => a.AppointmentDate).ThenBy(a => a.Oid)
            : query.OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.Oid);
        return await query.ToListAsync(cancellationToken);
    }

    public Task<bool> IsDoctorBookedAsync(Guid doctorId, DateTime at, CancellationToken cancellationToken = default) =>
        _context.Set<Appointment>().AnyAsync(
            a => !a.IsDeleted && a.DoctorId == doctorId && a.AppointmentDate == at && a.Status != "Cancelled",
            cancellationToken);

    public async Task<Appointment?> GetAppointmentWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Appointment>()
            .Include(a => a.Patient)
                .ThenInclude(p => p.Gender)
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdentityType)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Specialty)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Branch)
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Oid == id, cancellationToken);
    }
}
