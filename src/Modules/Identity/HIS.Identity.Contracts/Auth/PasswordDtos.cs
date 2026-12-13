namespace HIS.Identity.Contracts.Auth;

public sealed record ChangePasswordDto(string CurrentPassword, string NewPassword);

public sealed record ResetPasswordDto(string NewPassword);
