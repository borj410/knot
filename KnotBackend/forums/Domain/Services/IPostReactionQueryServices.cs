using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Services
{
    public interface IPostReactionQueryService
    {
        Task<(int Likes, int Dislikes)> Handle(GetReactionCountsQuery query); 
        Task<ReactionType> Handle(GetUserReactionStatusQuery query);
        Task<IEnumerable<Post>> Handle(GetPostsByReactionTypeQuery query);
    }
}