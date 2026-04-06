using KnotBackend.shared.Domain.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;

namespace KnotBackend.forums.Domain.Repositories
{
    public interface ICommentRepository : IAsyncRepository<Comment>
    {
        Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId);
        Task<(int PostId, int AuthorUserId)?> GetPostAndAuthorIdsByIdAsync(int commentId);
        Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(int userId);
    }
}