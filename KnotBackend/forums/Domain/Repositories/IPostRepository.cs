using KnotBackend.shared.Domain.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;

namespace KnotBackend.forums.Domain.Repositories
{
    /// <summary>
    /// Repository contract for <see cref="Post"/> entities.
    /// </summary>
    public interface IPostRepository : IAsyncRepository<Post>
    {
        /// <summary>
        /// Returns all posts for a specific forum.
        /// </summary>
        Task<IEnumerable<Post>> GetByForumIdAsync(int forumId);
        
        /// <summary>
        /// Returns all posts created by a specific user.
        /// </summary>
        Task<IEnumerable<Post>> GetPostsByUserIdAsync(int userId);
    }
}