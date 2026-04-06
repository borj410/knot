namespace KnotBackend.notifications.Domain.Model.Commands
{
    public record DeleteNotificationCommand(int NotificationId, int RequesterUserId);
}
