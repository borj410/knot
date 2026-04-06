using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.shared.Domain.Repositories; 

namespace KnotBackend.forums.Domain.Repositories
{
    public interface IForumRepository : IAsyncRepository<Forum>
    {
        Task<Forum> GetByIdWithMembersAsync(int id);
        Task<IEnumerable<Forum>> GetForumsByOwnerIdAsync(int ownerId);
    }
}
