using KnotBackend.notifications.Domain.Model.ValueObjects;

namespace KnotBackend.notifications.Interfaces.REST.Resources
{
    public record NotificationResource(
        int Id,
        int UserId,
        DateTime CreatedAt,
        ENotificationType Type,
        string Title,
        string Content,
        bool IsRead,
        bool IsHidden
    );
}
