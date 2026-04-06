using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;

namespace KnotBackend.forums.Application.Internal.QueryServices
{
    public class CommentQueryService : ICommentQueryService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentQueryService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<IEnumerable<Comment>> Handle(GetCommentsByPostIdQuery query)
        {
            return await _commentRepository.GetCommentsByPostIdAsync(query.PostId);
        }
        
        public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(int userId)
        {
            return await _commentRepository.GetCommentsByUserIdAsync(userId);
        }
    }
}
