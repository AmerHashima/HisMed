using System.Security.Cryptography;
using HIS.Identity.Domain;

namespace HIS.Identity.Application;

/// <summary>
/// PBKDF2 password hashes. Hashes written before the version prefix used 10,000 SHA-256 iterations; they still
/// verify, and are replaced with the current format the next time the user signs in.
/// </summary>
public static class PasswordHashing
{
    private const string CurrentVersion = "v2:";
    private const int CurrentIterations = 210_000;
    private const int LegacyIterations = 10_000;
    private const int HashSize = 32;

    public static void SetPassword(this SystemUser user, string password)
    {
        var salt = RandomNumberGenerator.GetBytes(32);
        user.SetPassword(CurrentVersion + Convert.ToBase64String(Current(password, salt)), Convert.ToBase64String(salt));
    }

    public static bool VerifyPassword(this SystemUser user, string password)
    {
        var salt = Convert.FromBase64String(user.PasswordSalt);
        return user.HasLegacyPasswordHash()
            ? CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(user.PasswordHash),
                Rfc2898DeriveBytes.Pbkdf2(password, salt, LegacyIterations, HashAlgorithmName.SHA256, HashSize))
            : CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(user.PasswordHash[CurrentVersion.Length..]),
                Current(password, salt));
    }

    public static bool HasLegacyPasswordHash(this SystemUser user) =>
        !user.PasswordHash.StartsWith(CurrentVersion, StringComparison.Ordinal);

    private static byte[] Current(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, CurrentIterations, HashAlgorithmName.SHA512, HashSize);
}
