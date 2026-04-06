using System.ComponentModel.DataAnnotations;

namespace KnotBackend.notifications.Interfaces.REST.Resources
{
    public record CreateNotificationResource(
        [Required] int UserId,
        [Required] string Type,
        DateTime CreatedAt,
        string? Title,
        string? Content
    );
}
