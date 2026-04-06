using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;

namespace KnotBackend.users.Domain.Services
{
    /// <summary>
    /// Command service contract for user-customer operations.
    /// </summary>
    public interface IUserCustomerCommandService
    {
        /// <summary>
        /// Creates a user customer.
        /// </summary>
        Task<UserCustomer> Handle(CreateUserCustomerCommand command);

        /// <summary>
        /// Updates a user customer.
        /// </summary>
        Task<UserCustomer> Handle(UpdateUserCustomerCommand command);

        /// <summary>
        /// Deletes a user customer.
        /// </summary>
        Task<bool> Handle(DeleteUserCustomerCommand command);

        /// <summary>
        /// Updates a user customer's subscription plan.
        /// </summary>
        Task<UserCustomer> Handle(UpdateUserCustomerSubscriptionCommand command);
    }
}