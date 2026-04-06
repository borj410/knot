using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using KnotBackend.shared.Domain.Constants;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Queries;
using KnotBackend.users.Domain.Model.ValueObjects;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;

namespace KnotBackend.users.Application.Internal.QueryServices
{
    /// <summary>
    /// Query service implementation for <see cref="UserCustomer"/> operations.
    /// </summary>
    public class UserCustomerQueryService : IUserCustomerQueryService
    {
        private readonly IUserCustomerRepository _userCustomerRepository;
        private readonly IUserAdminRepository _userAdminRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCustomerQueryService"/> class.
        /// </summary>
        public UserCustomerQueryService(IUserCustomerRepository userCustomerRepository, IUserAdminRepository userAdminRepository)
        {
            _userCustomerRepository = userCustomerRepository;
            _userAdminRepository = userAdminRepository;
        }

        /// <summary>
        /// Returns all user customers except the system deleted-user record.
        /// </summary>
        public async Task<IEnumerable<UserCustomer>> Handle(GetAllUserCustomerQuery query)
        {
            var allUsers = await _userCustomerRepository.GetAllAsync();
            return allUsers.Where(u => u.Id != UserConstants.DeletedUserId);
        }

        /// <summary>
        /// Returns a user customer by ID.
        /// </summary>
        public async Task<UserCustomer> Handle(GetUserCustomerByIdQuery query)
        {
            return await _userCustomerRepository.GetByIdAsync(query.UserCustomerId);
        }

        public async Task<bool> HasSellerPlanAsync(int userId)
        {
            var userCustomer = await _userCustomerRepository.GetByIdAsync(userId);
            if (userCustomer != null)
            {
                return userCustomer.Subscription == SubscriptionPlan.seller;
            }

            var userAdmin = await _userAdminRepository.GetByIdAsync(userId);
            return userAdmin != null;
        }
    }
}