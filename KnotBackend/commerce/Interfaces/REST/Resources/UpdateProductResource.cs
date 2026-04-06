using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record UpdateProductResource(
        [Required] string Name,
        [Required] string Description,
        [Required] decimal SalePrice,
        string Image
    );
}
