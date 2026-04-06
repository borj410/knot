using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;

namespace KnotBackend.forums.Application.Internal.QueryServices
{
    public class PostQueryService : IPostQueryService
    {
        private readonly IPostRepository _postRepository;

        public PostQueryService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<IEnumerable<Post>> Handle(GetAllPostsQuery query)
        {
            return await _postRepository.ListAsync(); 
        }

        public async Task<Post> Handle(GetPostByIdQuery query)
        {
            return await _postRepository.GetByIdAsync(query.PostId); 
        }

        public async Task<IEnumerable<Post>> Handle(GetPostsByForumIdQuery query)
        {
            return await _postRepository.GetByForumIdAsync(query.ForumId);
        }
        
        public async Task<bool> Handle(CheckPostAuthorQuery query)
        {
            var post = await _postRepository.GetByIdAsync(query.PostId);
            
            if (post == null)
            {
                return false;
            }
            
            return post.UserId == query.UserId;
        }

        public async Task<IEnumerable<Post>> GetPostsByUserIdAsync(int userId)
        {
            return await _postRepository.GetPostsByUserIdAsync(userId);
        }
    }
}
