using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;

namespace KnotBackend.forums.Domain.Services
{
    public interface IPostQueryService
    {
        Task<IEnumerable<Post>> Handle(GetAllPostsQuery query);
        Task<Post> Handle(GetPostByIdQuery query);
        Task<IEnumerable<Post>> Handle(GetPostsByForumIdQuery query);
        Task<bool> Handle(CheckPostAuthorQuery query);
        
        /// <summary>
        /// Returns all posts created by a specific user.
        /// </summary>
        Task<IEnumerable<Post>> GetPostsByUserIdAsync(int userId);
    }
}