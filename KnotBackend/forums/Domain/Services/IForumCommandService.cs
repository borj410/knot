using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;

namespace KnotBackend.forums.Domain.Services
{

    public interface IForumCommandService
    {
        Task<Forum> Handle(CreateForumCommand command);
        Task<Forum> Handle(UpdateForumCommand command);
        Task<bool> Handle(DeleteForumCommand command);
    }
}