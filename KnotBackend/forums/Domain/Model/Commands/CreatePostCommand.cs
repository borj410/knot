namespace KnotBackend.forums.Domain.Model.Commands
{
    public record CreatePostCommand(
        int ForumId,
        int UserId, 
        string Content,
        string Img
    );
}
