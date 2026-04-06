using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Queries;

namespace KnotBackend.notifications.Domain.Services
{
    public interface INotificationQueryService
    {
        Task<Notification?> Handle(GetNotificationByIdQuery query);
        Task<IEnumerable<Notification>> Handle(GetAllNotificationsByUserIdQuery query);
        Task<IEnumerable<Notification>> Handle(GetAllNotificationsQuery query);
    }
}
