using System.Threading.Tasks;

namespace KnotBackend.users.Interfaces.ACL
{
    /// <summary>
    /// ACL facade interface for user-customer operations.
    /// </summary>
    public interface IUserCustomerContextFacade
    {
        /// <summary>
        /// Creates a user customer and returns its ID.
        /// </summary>
        Task<int> CreateUserCustomer(string display, string username, string email, string icon, string phrase);

        /// <summary>
        /// Checks whether a user customer exists by ID.
        /// </summary>
        Task<bool> ExistsUserCustomerById(int id);

        /// <summary>
        /// Returns a lightweight cross-context profile for a user customer.
        /// </summary>
        Task<UserCustomerAclProfile?> GetUserCustomerProfileById(int id);

        /// <summary>
        /// Updates a user customer's username without committing the transaction.
        /// </summary>
        Task<bool> UpdateUsername(int id, string newUsername);

        /// <summary>
        /// Checks whether a user customer currently has seller subscription.
        /// </summary>
        Task<bool> HasSellerPlanAsync(int id);

        /// <summary>
        /// Adds capital to a user customer account.
        /// </summary>
        /// <param name="id">Target customer user ID.</param>
        /// <param name="amount">Amount to add.</param>
        /// <returns>True if the customer exists and was updated; otherwise false.</returns>
        Task<bool> AddCapitalToUserCustomerAsync(int id, decimal amount);
    }
}