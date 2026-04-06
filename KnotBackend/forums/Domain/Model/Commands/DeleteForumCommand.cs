namespace KnotBackend.forums.Domain.Model.Commands
{
    public record DeleteForumCommand(
        int UserCustomerId,
        int ForumId
    );
}
