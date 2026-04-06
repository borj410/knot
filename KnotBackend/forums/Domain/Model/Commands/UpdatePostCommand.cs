namespace KnotBackend.forums.Domain.Model.Commands
{
    public record UpdatePostCommand(
        int PostId,
        int UserId,
        string Content,
        string Img
    );
}
