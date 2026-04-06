using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;

namespace KnotBackend.forums.Domain.Services
{
    public interface ICommentCommandService
    {
        Task<Comment> Handle(CreateCommentCommand command);
        Task<bool> Handle(DeleteCommentCommand command);
    }
}