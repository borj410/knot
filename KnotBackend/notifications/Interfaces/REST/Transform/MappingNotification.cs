using AutoMapper;
using KnotBackend.notifications.Domain.Model.Aggregates;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Model.ValueObjects;
using KnotBackend.notifications.Interfaces.REST.Resources;

namespace KnotBackend.notifications.Interfaces.REST.Transform
{
    public class NotificationsMappingProfile : Profile
    {
        public NotificationsMappingProfile()
        {
            CreateMap<CreateNotificationResource, CreateNotificationCommand>()
                .ForCtorParam(nameof(CreateNotificationCommand.Type), opt =>
                    opt.MapFrom(src => ParseType(src.Type)));

            CreateMap<Notification, NotificationResource>();
        }

        private static ENotificationType ParseType(string value)
        {
            if (Enum.TryParse<ENotificationType>(value, true, out var result))
            {
                return result;
            }

            return ENotificationType.Default;
        }
    }
}
