namespace KnotBackend.forums.Domain.Model.Commands
{
    public record JoinForumCommand(
        int UserCustomerId,
        int ForumId
    );
}
