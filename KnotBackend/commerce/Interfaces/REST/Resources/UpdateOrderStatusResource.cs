using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record UpdateOrderStatusResource(
        [Required] string Status
    );
}
