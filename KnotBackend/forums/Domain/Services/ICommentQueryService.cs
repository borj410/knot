using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;

namespace KnotBackend.forums.Domain.Services
{
    public interface ICommentQueryService
    {
        Task<IEnumerable<Comment>> Handle(GetCommentsByPostIdQuery query);
        
        /// <summary>
        /// Returns all comments created by a specific user.
        /// </summary>
        Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(int userId);
    }
}