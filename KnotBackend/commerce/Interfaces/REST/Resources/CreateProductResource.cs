using KnotBackend.commerce.Domain.Model.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record CreateProductResource(
        [Required] string Name,
        [Required] string Description,
        [Required] decimal CostPrice,
        [Required] decimal SalePrice,
        [Required] int Stock,
        [Required] Category Category,
        string Image
    );
}
