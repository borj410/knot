namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record ReactionCountsResource(
        int Likes,
        int Dislikes
    );
}