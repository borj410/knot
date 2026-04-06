using System.ComponentModel.DataAnnotations;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Commands
{
    public record PostReactionCommand(
        [Required] int UserId,
        [Required] int PostId,
        [Required] ReactionType Type
    );
}
