namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record OrderItemResource(
        int Id,
        int ProductId,
        string ProductName,
        string ProductSeller,
        decimal ProductPrice,
        string ProductImage,
        int Quantity,
        decimal ItemTotal
    );
}
