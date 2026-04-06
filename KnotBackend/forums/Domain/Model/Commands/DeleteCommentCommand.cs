namespace KnotBackend.forums.Domain.Model.Commands
{
    public record DeleteCommentCommand(
        int CommentId,
        int UserId
    );
}
