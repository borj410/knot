using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Commands
{
    public record UpdateForumCommand(
        int ForumId,
        int UserCustomerId,
        string Name,
        string Description,
        ForumType Type, 
        string Image, 
        string Banner
    );
}