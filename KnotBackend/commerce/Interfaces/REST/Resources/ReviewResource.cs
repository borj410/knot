namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record ReviewResource(
        int Id,
        int ProductId,
        int UserCustomerId,
        string Content,
        int Stars
    );
}
