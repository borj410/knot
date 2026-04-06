using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record UpdateProductStockResource(
        [Required] [Range(1, int.MaxValue)] int QuantityToAdd
    );
}
