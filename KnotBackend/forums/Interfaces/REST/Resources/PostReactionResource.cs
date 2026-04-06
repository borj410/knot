using System;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    /// <summary>
    /// Response resource that represents a user's reaction to a post.
    /// </summary>
    public record PostReactionResource(
        int Id,
        int UserId,
        int PostId,
        ReactionType Type,
        DateTime UpdatedAt
    );
}