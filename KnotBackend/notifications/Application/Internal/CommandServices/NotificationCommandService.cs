using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Repositories;
using KnotBackend.notifications.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using System;

namespace KnotBackend.notifications.Application.Internal.CommandServices
{
    public class NotificationCommandService : INotificationCommandService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationCommandService(INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
        {
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Notification> Handle(CreateNotificationCommand command)
        {
            var notification = new Notification(
                command.UserId,
                command.Type,
                command.CreatedAt,
                command.Title,
                command.Content);
            await _notificationRepository.AddAsync(notification);
            await _unitOfWork.CompleteAsync();
            return notification;
        }

        public async Task Handle(HideAllNotificationsForUserCommand command)
        {
            var activeNotifications = await _notificationRepository.GetActiveByUserIdAsync(command.UserId);

            foreach (var notification in activeNotifications)
            {
                notification.Hide();
                await _notificationRepository.UpdateAsync(notification);
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> Handle(DeleteNotificationCommand command)
        {
            var notification = await _notificationRepository.GetByIdAsync(command.NotificationId);
            if (notification == null)
            {
                return false;
            }

            if (notification.UserId != command.RequesterUserId)
            {
                throw new UnauthorizedAccessException("Only the notification recipient can delete it.");
            }

            await _notificationRepository.DeleteAsync(notification);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
