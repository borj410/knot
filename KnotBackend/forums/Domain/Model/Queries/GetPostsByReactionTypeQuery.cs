using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Queries
{
    public record GetPostsByReactionTypeQuery(int UserId, ReactionType Type);
}