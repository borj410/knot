using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Queries;

namespace KnotBackend.users.Domain.Services
{
    /// <summary>
    /// Query service contract for user-admin operations.
    /// </summary>
    public interface IUserAdminQueryService
    {
        /// <summary>
        /// Returns all user admins.
        /// </summary>
        Task<IEnumerable<UserAdmin>> Handle(GetAllUserAdminQuery query);
    }
}