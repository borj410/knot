namespace KnotBackend.forums.Domain.Model.Queries
{
    public record CheckPostAuthorQuery(
        int PostId,
        int UserId
    );
}
