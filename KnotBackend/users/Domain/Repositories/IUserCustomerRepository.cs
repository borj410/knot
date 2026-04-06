using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;

namespace KnotBackend.users.Domain.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="UserCustomer"/> entities.
    /// </summary>
    public interface IUserCustomerRepository
    {
        /// <summary>
        /// Returns a user customer by ID.
        /// </summary>
        Task<UserCustomer> GetByIdAsync(int id);

        /// <summary>
        /// Returns all user customers.
        /// </summary>
        Task<IEnumerable<UserCustomer>> GetAllAsync();

        /// <summary>
        /// Returns a user customer by username.
        /// </summary>
        Task<UserCustomer> GetByUsernameAsync(string username); 

        /// <summary>
        /// Adds a user customer.
        /// </summary>
        Task AddAsync(UserCustomer userCustomer);

        /// <summary>
        /// Updates a user customer.
        /// </summary>
        Task UpdateAsync(UserCustomer userCustomer);

        /// <summary>
        /// Deletes a user customer.
        /// </summary>
        Task DeleteAsync(UserCustomer userCustomer);

        /// <summary>
        /// Returns a user customer by email.
        /// </summary>
        Task<UserCustomer> GetByEmailAsync(string email);

        /// <summary>
        /// Checks whether a username already exists.
        /// </summary>
        Task<bool> ExistsByUsernameAsync(string username);

        /// <summary>
        /// Checks whether an email already exists.
        /// </summary>
        Task<bool> ExistsByEmailAsync(string email);
    }
}