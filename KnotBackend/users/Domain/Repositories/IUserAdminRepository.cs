using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;

namespace KnotBackend.users.Domain.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="UserAdmin"/> entities.
    /// </summary>
    public interface IUserAdminRepository
    {
        /// <summary>
        /// Returns a user admin by ID.
        /// </summary>
        Task<UserAdmin> GetByIdAsync(int id);

        /// <summary>
        /// Returns all user admins.
        /// </summary>
        Task<IEnumerable<UserAdmin>> GetAllAsync();

        /// <summary>
        /// Adds a user admin.
        /// </summary>
        Task AddAsync(UserAdmin userAdmin);

        /// <summary>
        /// Updates a user admin.
        /// </summary>
        Task UpdateAsync(UserAdmin userAdmin); 

        /// <summary>
        /// Deletes a user admin by ID.
        /// </summary>
        Task DeleteAsync(int id); 
    }
}