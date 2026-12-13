using HIS.SharedKernel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS.Security.Domain;

[Table("Roles")]
public class Role : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    /// <summary>Administrators always hold every permission, so the hospital can never lock itself out.</summary>
    public bool IsAdministrator => IsAdministratorName(Name);

    public static bool IsAdministratorName(string? name) =>
        string.Equals(name, "Admin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(name, "System Admin", StringComparison.OrdinalIgnoreCase);
}
