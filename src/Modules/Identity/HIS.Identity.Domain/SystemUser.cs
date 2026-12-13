using HIS.ReferenceData.Domain;
using HIS.Security.Domain;
using HIS.SharedKernel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS.Identity.Domain;

[Table("SystemUsers")]
public class SystemUser : BaseEntity
{
    public const int MaxFailedLogins = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string PasswordSalt { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? Mobile { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? MiddleName { get; set; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    // Foreign Key for Gender
    public Guid? GenderLookupId { get; set; }
    [ForeignKey(nameof(GenderLookupId))]
    public virtual AppLookupDetail? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    // Foreign Key for Role
    [Required]
    public Guid? RoleId { get; set; }
    [ForeignKey(nameof(RoleId))]
    public virtual Role Role { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public DateTime? LastLogin { get; set; }

    public int FailedLoginCount { get; set; } = 0;

    public DateTime? LockoutEnd { get; set; }

    public DateTime? PasswordExpiry { get; set; }

    public bool TwoFactorEnabled { get; set; } = false;

    public bool IsLockedOut(DateTime now) => LockoutEnd > now;

    public void RecordFailedLogin(DateTime now)
    {
        // An expired lock starts a fresh count; otherwise one typo would lock the account again.
        if (LockoutEnd <= now)
        {
            LockoutEnd = null;
            FailedLoginCount = 0;
        }

        if (++FailedLoginCount >= MaxFailedLogins)
            LockoutEnd = now.Add(LockoutDuration);
    }

    public void RecordSuccessfulLogin(DateTime now)
    {
        Unlock();
        LastLogin = now;
    }

    public void SetPassword(string hash, string salt)
    {
        PasswordHash = hash;
        PasswordSalt = salt;
    }

    public void Unlock()
    {
        FailedLoginCount = 0;
        LockoutEnd = null;
    }
}
