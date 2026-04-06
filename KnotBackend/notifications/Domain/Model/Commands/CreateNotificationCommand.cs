using KnotBackend.notifications.Domain.Model.ValueObjects;

namespace KnotBackend.notifications.Domain.Model.Commands
{
    public record CreateNotificationCommand(
        int UserId,
        ENotificationType Type,
        DateTime CreatedAt,
        string? Title = null,
        string? Content = null
    );
}
