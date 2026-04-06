using System.ComponentModel.DataAnnotations;

namespace KnotBackend.notifications.Interfaces.REST.Resources
{
    public record HideAllNotificationsForUserResource(
        [Required] int UserId
    );
}
