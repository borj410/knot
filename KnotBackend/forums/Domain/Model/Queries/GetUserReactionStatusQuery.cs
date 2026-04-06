namespace KnotBackend.forums.Domain.Model.Queries
{
    public record GetUserReactionStatusQuery(int UserId, int PostId);
}