using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.ValueObjects;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.forums.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository implementation for <see cref="PostReaction"/> entities.
    /// </summary>
    public class PostReactionRepository : BaseRepository<PostReaction>, IPostReactionRepository
    {
        public PostReactionRepository(AppDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Returns a post reaction by user ID and post ID.
        /// </summary>
        public async Task<PostReaction> GetByUserIdAndPostIdAsync(int userId, int postId)
        {
            return await Context.Set<PostReaction>()
                .FirstOrDefaultAsync(pr => pr.UserId == userId && pr.PostId == postId);
        }
        
        public async Task AddAsync(PostReaction entity)
        {
            await Context.Set<PostReaction>().AddAsync(entity);
        }
        
        public async Task UpdateAsync(PostReaction entity)
        {
            Context.Set<PostReaction>().Update(entity);
            await Task.CompletedTask;
        }
        
        public async Task DeleteAsync(PostReaction entity)
        {
            Context.Set<PostReaction>().Remove(entity);
            await Task.CompletedTask;
        }
        
        public async Task<PostReaction> GetByIdAsync(int id)
        {
             return await Context.Set<PostReaction>().FirstOrDefaultAsync(pr => pr.Id == id);
        }
        
        public Task<IEnumerable<PostReaction>> ListAsync()
        {
            throw new NotImplementedException(); 
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await Context.Set<PostReaction>().AnyAsync(pr => pr.Id == id);
        }
        
        public async Task<(int Likes, int Dislikes)> GetReactionCountsByPostIdAsync(int postId)
        {
            var reactions = await Context.Set<PostReaction>()
                .Where(pr => pr.PostId == postId)
                .ToListAsync();

            var likes = reactions.Count(pr => pr.Type == ReactionType.Like);
            var dislikes = reactions.Count(pr => pr.Type == ReactionType.Dislike);

            return (likes, dislikes);
        }
        
        public async Task<IEnumerable<int>> GetPostIdsByUserIdAndReactionTypeAsync(int userId, ReactionType type)
        {
            return await Context.Set<PostReaction>()
                .Where(pr => pr.UserId == userId && pr.Type == type)
                .Select(pr => pr.PostId)
                .ToListAsync();
        }
    }
}