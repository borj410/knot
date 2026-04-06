using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Commands;

namespace KnotBackend.notifications.Domain.Services
{
    public interface INotificationCommandService
    {
        Task<Notification> Handle(CreateNotificationCommand command);
        Task Handle(HideAllNotificationsForUserCommand command);
        Task<bool> Handle(DeleteNotificationCommand command);
    }
}
