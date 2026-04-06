using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Commands
{
    public record CreateForumCommand(
        string Name,
        string Description,
        ForumType Type, 
        int OwnerId,
        string Image, 
        string Banner 
    );
}