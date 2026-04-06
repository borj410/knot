namespace KnotBackend.forums.Domain.Model.Commands
{
    public record LeaveForumCommand(int UserCustomerId, int ForumId);
}