using HIS.Practitioners.Domain;
using HIS.ReferenceData.Domain;
using HIS.SharedKernel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS.Scheduling.Domain;

[Table("DoctorScheduleExceptions")]
public class DoctorScheduleException : BaseEntity
{
    [Required]
    public Guid DoctorId { get; set; }
    [ForeignKey(nameof(DoctorId))]
    public virtual Doctor Doctor { get; set; } = null!;

    [Required]
    public DateOnly ExceptionDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }
    public Guid DayOfWeekId { get; set; }
    [ForeignKey(nameof(DayOfWeekId))]
    public  virtual AppLookupDetail Days { get; set; }

    [MaxLength(30)]
    public string? ExceptionType { get; set; } // Holiday, Leave, Conference

    [MaxLength(255)]
    public string? Reason { get; set; }
}