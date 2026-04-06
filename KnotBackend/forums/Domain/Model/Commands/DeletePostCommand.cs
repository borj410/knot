namespace KnotBackend.forums.Domain.Model.Commands
{
    public record DeletePostCommand(
        int PostId,
        int UserId
    );
}
