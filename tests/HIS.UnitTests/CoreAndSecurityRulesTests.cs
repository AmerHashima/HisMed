using System.Security.Cryptography;
using FluentAssertions;
using HIS.Core.Domain;
using HIS.Identity.Application;
using HIS.Identity.Domain;
using HIS.Organization.Domain;
using HIS.Security.Domain;

namespace HIS.UnitTests;

public class CoreAndSecurityRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Deny_Beats_Allow_And_Expired_Exceptions_Do_Not_Count()
    {
        var result = EffectivePermissions.Resolve(
            ["patients.view", "patients.delete"],
            [
                new UserPermission { PermissionCode = "patients.delete", Effect = PermissionEffect.Deny },
                new UserPermission { PermissionCode = "roles.view", Effect = PermissionEffect.Allow, ValidTo = Now.AddDays(1) },
                new UserPermission { PermissionCode = "users.view", Effect = PermissionEffect.Allow, ValidTo = Now }
            ],
            Now);

        result.Should().BeEquivalentTo("patients.view", "roles.view");
    }

    [Fact]
    public void Passwords_Saved_By_The_Old_Version_Still_Work()
    {
        var salt = RandomNumberGenerator.GetBytes(32);
        var user = new SystemUser
        {
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2("Passw0rd!", salt, 10_000, HashAlgorithmName.SHA256, 32))
        };
        user.HasLegacyPasswordHash().Should().BeTrue();
        user.VerifyPassword("Passw0rd!").Should().BeTrue();

        user.SetPassword("Passw0rd!");

        user.HasLegacyPasswordHash().Should().BeFalse();
        user.VerifyPassword("Passw0rd!").Should().BeTrue();
        user.VerifyPassword("passw0rd!").Should().BeFalse();
        user.PasswordHash.Length.Should().BeLessThanOrEqualTo(256);
    }

    [Fact]
    public void One_Mistake_After_A_Lock_Expires_Does_Not_Lock_Again()
    {
        var user = new SystemUser();
        var now = Now.UtcDateTime;
        for (var attempt = 0; attempt < SystemUser.MaxFailedLogins; attempt++)
            user.RecordFailedLogin(now);
        user.IsLockedOut(now).Should().BeTrue();

        var later = now.Add(SystemUser.LockoutDuration).AddSeconds(1);
        user.RecordFailedLogin(later);

        user.IsLockedOut(later).Should().BeFalse();
        user.FailedLoginCount.Should().Be(1);
    }

    [Fact]
    public void A_Counter_Never_Moves_Back()
    {
        var sequence = new NumberSequence("INVOICE", null, "inv-", 10, 6);

        sequence.Invoking(item => item.Update("INV-", 9, 6, true)).Should().Throw<ArgumentOutOfRangeException>();
        NumberSequence.Format(sequence.Prefix, sequence.NextNumber, sequence.Padding).Should().Be("INV-000010");
    }

    [Theory]
    [InlineData(TaxTreatment.Standard, 15, true)]
    [InlineData(TaxTreatment.Standard, 0, false)]
    [InlineData(TaxTreatment.ZeroRated, 0, true)]
    [InlineData(TaxTreatment.Exempt, 14, false)]
    public void Only_Standard_Tax_Has_A_Rate(TaxTreatment treatment, int percentage, bool valid) =>
        TaxCode.IsValidPercentage(treatment, percentage).Should().Be(valid);

    [Theory]
    [InlineData("EG", "123456789", true)]
    [InlineData("EG", "12345678", false)]
    [InlineData("SA", "300000000000003", true)]
    [InlineData("SA", "100000000000003", false)]
    [InlineData("AE", "anything", true)]
    public void Tax_Numbers_Follow_The_Country(string country, string taxNumber, bool valid) =>
        Facility.IsValidTaxNumber(country, taxNumber).Should().Be(valid);
}
