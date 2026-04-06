using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;

namespace KnotBackend.forums.Domain.Services
{
    /// <summary>
    /// Command service contract for user-forum memberships.
    /// </summary>
    public interface IUserForumCommandService
    {
        /// <summary>
        /// Handles the command to join a forum.
        /// </summary>
        Task<UserForum> Handle(JoinForumCommand command);

        /// <summary>
        /// Handles the command to leave a forum.
        /// </summary>
        Task<bool> Handle(LeaveForumCommand command); 
    }
}