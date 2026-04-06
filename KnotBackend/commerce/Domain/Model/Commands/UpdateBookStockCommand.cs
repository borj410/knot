using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record UpdateProductStockCommand(
        [Required] int ProductId,
        [Required] int QuantityToAdd 
    );
}