using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.forums.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository implementation for <see cref="UserForum"/> memberships.
    /// </summary>
    public class UserForumRepository : BaseRepository<UserForum>, IUserForumRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserForumRepository"/> class.
        /// </summary>
        public UserForumRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Returns a membership by user ID and forum ID.
        /// </summary>
        public async Task<UserForum> GetByUserAndForumIdsAsync(int userCustomerId, int forumId)
        {
            return await Context.UserForums 
                .FirstOrDefaultAsync(uc => uc.UserCustomerId == userCustomerId && uc.ForumId == forumId);
        }
        
    }
}