using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.users.Application.ACL;

public class UserAdminContextFacade : IUserAdminContextFacade
{
    private readonly IUserAdminRepository _userAdminRepository;

    public UserAdminContextFacade(IUserAdminRepository userAdminRepository)
    {
        _userAdminRepository = userAdminRepository;
    }

    public async Task<bool> ExistsUserAdminById(int id)
    {
        var admin = await _userAdminRepository.GetByIdAsync(id);
        return admin != null;
    }

    public async Task<bool> ValidateAdminSecurityPin(int id, string securityPin)
    {
        var admin = await _userAdminRepository.GetByIdAsync(id);
        if (admin == null) return false;
        return admin.SecurityPin == securityPin;
    }

    public async Task<UserAdminAclProfile?> GetUserAdminProfileById(int id)
    {
        var admin = await _userAdminRepository.GetByIdAsync(id);
        if (admin == null) return null;

        return new UserAdminAclProfile(
            admin.Id,
            admin.Display,
            admin.Username,
            string.Empty
        );
    }

    public async Task<bool> UpdateUsername(int id, string newUsername)
    {
        var admin = await _userAdminRepository.GetByIdAsync(id);
        if (admin == null) return false;

        admin.UpdateUsername(newUsername);
        await _userAdminRepository.UpdateAsync(admin);
        return true;
    }

    /// <summary>
    /// Adds capital to the target admin without committing transaction scope.
    /// </summary>
    public async Task<bool> AddCapitalToUserAdminAsync(int id, decimal amount)
    {
        var admin = await _userAdminRepository.GetByIdAsync(id);
        if (admin == null)
        {
            return false;
        }

        admin.AddCapital(amount);
        await _userAdminRepository.UpdateAsync(admin);
        return true;
    }
}