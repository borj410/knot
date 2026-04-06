using System;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    /// <summary>
    /// Response resource that represents a comment.
    /// </summary>
    public record CommentResource(
        int Id,
        int PostId,
        int UserId,
        string Username,
        string Content,
        DateTime CreatedAt
    );
}