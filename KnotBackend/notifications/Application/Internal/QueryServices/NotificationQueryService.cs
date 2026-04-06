using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Queries;
using KnotBackend.notifications.Domain.Repositories;
using KnotBackend.notifications.Domain.Services;

namespace KnotBackend.notifications.Application.Internal.QueryServices
{
    public class NotificationQueryService : INotificationQueryService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationQueryService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<Notification?> Handle(GetNotificationByIdQuery query)
        {
            return await _notificationRepository.GetByIdAsync(query.NotificationId);
        }

        public async Task<IEnumerable<Notification>> Handle(GetAllNotificationsByUserIdQuery query)
        {
            return await _notificationRepository.GetActiveByUserIdAsync(query.UserId);
        }

        public async Task<IEnumerable<Notification>> Handle(GetAllNotificationsQuery query)
        {
            return await _notificationRepository.GetAllAsync();
        }
    }
}
