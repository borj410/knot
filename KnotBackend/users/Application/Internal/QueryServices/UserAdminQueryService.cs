using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Queries;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;

namespace KnotBackend.users.Application.Internal.QueryServices
{
    /// <summary>
    /// Query service implementation for <see cref="UserAdmin"/> operations.
    /// </summary>
    public class UserAdminQueryService : IUserAdminQueryService
    {
        private readonly IUserAdminRepository _userAdminRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAdminQueryService"/> class.
        /// </summary>
        public UserAdminQueryService(IUserAdminRepository userAdminRepository)
        {
            _userAdminRepository = userAdminRepository;
        }

        /// <summary>
        /// Returns all user admins.
        /// </summary>
        public async Task<IEnumerable<UserAdmin>> Handle(GetAllUserAdminQuery query)
        {
            return await _userAdminRepository.GetAllAsync();
        }
    }
}