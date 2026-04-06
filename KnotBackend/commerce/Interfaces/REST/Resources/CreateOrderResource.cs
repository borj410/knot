using KnotBackend.commerce.Domain.Model.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record CreateOrderResource(
        [Required] [EmailAddress] string UserEmail,
        [Required] [Phone] string UserPhone,
        [Required] string UserFullName,
        [Required] string RecipientName,
        [Required] OrderStatus Status,
        [Required] bool IsDelivery,
        ShippingResource? ShippingDetails
    );
}
