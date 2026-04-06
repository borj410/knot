using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.forums.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository implementation for <see cref="Post"/> entities.
    /// </summary>
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PostRepository"/> class.
        /// </summary>
        public PostRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Returns posts that belong to a specific forum.
        /// </summary>
        public async Task<IEnumerable<Post>> GetByForumIdAsync(int forumId)
        {
            return await this.Context.Set<Post>()
                .Include(p => p.Forum)
                .Where(p => p.ForumId == forumId)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<Post>> GetPostsByUserIdAsync(int userId)
        {
            return await Context.Posts
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }
    }
}