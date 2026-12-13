using System.ComponentModel.DataAnnotations;

namespace HIS.Identity.Contracts.Auth;

public class RefreshTokenDto
{
    /// <summary>Accepted for older clients and ignored: the refresh token alone identifies the session.</summary>
    public string? Token { get; set; }

    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
