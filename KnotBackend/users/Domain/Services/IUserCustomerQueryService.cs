using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Queries;

namespace KnotBackend.users.Domain.Services
{
    /// <summary>
    /// Query service contract for user-customer operations.
    /// </summary>
    public interface IUserCustomerQueryService
    {
        /// <summary>
        /// Returns all user customers.
        /// </summary>
        Task<IEnumerable<UserCustomer>> Handle(GetAllUserCustomerQuery query);

        /// <summary>
        /// Returns a user customer by ID.
        /// </summary>
        Task<UserCustomer> Handle(GetUserCustomerByIdQuery query);
        
        Task<bool> HasSellerPlanAsync(int userId);
    }
}