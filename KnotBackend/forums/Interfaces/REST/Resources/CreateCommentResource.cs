using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    /// <summary>
    /// Request resource for creating a comment.
    /// </summary>
    public record CreateCommentResource(
        [Required] int PostId,
        [Required] string Content
    );
}