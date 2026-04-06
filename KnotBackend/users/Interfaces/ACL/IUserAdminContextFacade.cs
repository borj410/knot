namespace KnotBackend.users.Interfaces.ACL;

public interface IUserAdminContextFacade
{
    Task<bool> ExistsUserAdminById(int id);
    Task<bool> ValidateAdminSecurityPin(int id, string securityPin);
    Task<UserAdminAclProfile?> GetUserAdminProfileById(int id);
    Task<bool> UpdateUsername(int id, string newUsername);

    /// <summary>
    /// Adds capital to an admin account.
    /// </summary>
    /// <param name="id">Target admin user ID.</param>
    /// <param name="amount">Amount to add.</param>
    /// <returns>True if the admin exists and was updated; otherwise false.</returns>
    Task<bool> AddCapitalToUserAdminAsync(int id, decimal amount);
}