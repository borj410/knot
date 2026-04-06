using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record UserReactionStatusResource(
        ReactionType Status // None, Like, or Dislike
    );
}