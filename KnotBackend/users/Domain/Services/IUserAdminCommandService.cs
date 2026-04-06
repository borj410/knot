using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;

namespace KnotBackend.users.Domain.Services
{
    /// <summary>
    /// Command service contract for user-admin operations.
    /// </summary>
    public interface IUserAdminCommandService
    {
        /// <summary>
        /// Updates a user admin.
        /// </summary>
        Task<UserAdmin?> Handle(UpdateUserAdminCommand command); 

        /// <summary>
        /// Adds capital to a specific user admin account.
        /// </summary>
        Task<UserAdmin?> UpdateUserAdminCapitalAsync(int userAdminId, decimal amountToAdd);
    }
}