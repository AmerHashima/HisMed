namespace HIS.Identity.Application.Abstractions;

/// <summary>Stops user management from being used to gain access that the acting user does not have.</summary>
public interface IUserAccountGuard
{
    /// <summary>Throws when the acting user may not give out <paramref name="roleId"/> or manage someone who has it.</summary>
    Task EnsureCanManageRoleAsync(Guid? roleId, CancellationToken cancellationToken = default);

    bool IsCurrentUser(Guid userId);
}
