using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.ValueObjects;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.forums.Domain.Repositories
{
    public interface IPostReactionRepository : IAsyncRepository<PostReaction>
    {
        Task<PostReaction> GetByUserIdAndPostIdAsync(int userId, int postId);
        
        Task<(int Likes, int Dislikes)> GetReactionCountsByPostIdAsync(int postId);
        
        Task<IEnumerable<int>> GetPostIdsByUserIdAndReactionTypeAsync(int userId, ReactionType type);
    }   
}