using HIS.SharedKernel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS.Organization.Domain;

[Table("Specialties")]
public class Specialty : BaseEntity
{
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty; // NPHIES / Internal Code

    [Required]
    [MaxLength(100)]
    public string NameAr { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string NameEn { get; set; } = string.Empty;

    public int? DefaultVisitDuration { get; set; } // Minutes

    [Column(TypeName = "decimal(10,2)")]
    public decimal? DefaultPrice { get; set; }

    public bool IsActive { get; set; } = true;
}