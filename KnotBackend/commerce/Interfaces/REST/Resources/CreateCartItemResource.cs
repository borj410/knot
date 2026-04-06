using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record CreateCartItemResource(
        [Required] int ProductId,
        [Required] [Range(1, 5)] int Quantity
    );
}
