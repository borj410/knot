using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record ShippingResource(
        [Required] string Address,
        [Required] string City,
        [Required] string District,
        [Required] string Reference
    );
}
