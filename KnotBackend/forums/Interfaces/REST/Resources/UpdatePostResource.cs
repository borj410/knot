using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    /// <summary>
    /// Resource for updating an existing post.
    /// </summary>
    public record UpdatePostResource(
        [Required] string Content,
        string? Img
    );
}