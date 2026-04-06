namespace KnotBackend.forums.Domain.Model.Commands
{
    public record CreateCommentCommand(
        int PostId,
        int UserId,
        string Content
    );
}
