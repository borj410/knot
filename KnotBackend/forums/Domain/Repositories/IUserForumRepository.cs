using KnotBackend.shared.Domain.Repositories; 
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;

namespace KnotBackend.forums.Domain.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="UserForum"/> memberships.
    /// </summary>
    public interface IUserForumRepository : IAsyncRepository<UserForum> 
    {
        /// <summary>
        /// Returns a membership by user ID and forum ID.
        /// </summary>
        Task<UserForum> GetByUserAndForumIdsAsync(int userCustomerId, int forumId);
    }
}