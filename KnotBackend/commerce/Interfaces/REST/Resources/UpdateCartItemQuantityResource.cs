using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record UpdateCartItemQuantityResource(
        [Required] [Range(0, int.MaxValue)] int NewQuantity
    );
}
