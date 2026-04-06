namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record CartItemResource(
        int Id,
        int ProductId,
        int Quantity,
        int UserCustomerId
    );
}
