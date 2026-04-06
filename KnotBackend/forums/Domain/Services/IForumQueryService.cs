using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Queries;

namespace KnotBackend.forums.Domain.Services
{

    public interface IForumQueryService
    {
        Task<IEnumerable<Forum>> Handle(GetAllForumsQuery query);
        Task<Forum> Handle(GetForumByIdQuery query);
        Task<bool> Handle(CheckUserJoinedQuery query);
        Task<bool> Handle(CheckUserOwnerQuery query);
        Task<ForumMembersDetailsResult> Handle(GetForumMembersQuery query);
        Task<IEnumerable<Forum>> GetForumsByOwnerIdAsync(int ownerId);
    }
}