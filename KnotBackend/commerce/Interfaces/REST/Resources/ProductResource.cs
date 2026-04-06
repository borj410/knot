using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record ProductResource(
        int Id,
        string Name,
        string Description,
        int SellerId,
        decimal CostPrice,
        decimal SalePrice,
        int Stock,
        Category Category,
        string Image,
        bool IsActive
    );
}
