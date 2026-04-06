using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;

namespace KnotBackend.forums.Domain.Services;

public interface IPostReactionCommandService
{
    Task<PostReaction?> Handle(PostReactionCommand command);
}