using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record OrderResource(
        int Id,
        string Code,
        int UserCustomerId,
        string UserEmail,
        string UserPhone,
        string UserFullName,
        string RecipientName,
        bool IsDelivery,
        ShippingResource? Shipping,
        decimal Total,
        DateTime Date,
        OrderStatus Status,
        IEnumerable<OrderItemResource> Items
    );
}
