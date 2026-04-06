using System.ComponentModel.DataAnnotations;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    /// <summary>
    /// Resource for creating, updating, or removing a post reaction.
    /// </summary>
    public record ReactToPostResource(
        [Required] ReactionType Type // 1: Like, 2: Dislike, 0: None
    );
}