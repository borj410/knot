using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record CreateProductCommand(
        string Name,
        string Description,
        int SellerId,
        decimal CostPrice,
        decimal SalePrice,
        int Stock,
        Category Category,
        string Image
    );
}