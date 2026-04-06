using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;

namespace KnotBackend.forums.Domain.Services
{
    public interface IPostCommandService
    {
        Task<Post> Handle(CreatePostCommand command);
        Task<Post> Handle(UpdatePostCommand command);
        Task<bool> Handle(DeletePostCommand command);
    }
}