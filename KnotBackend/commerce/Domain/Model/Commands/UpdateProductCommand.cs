namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record UpdateProductCommand(
        int Id, 
        string Name, 
        string Description, 
        decimal SalePrice, 
        string Image
    );
}