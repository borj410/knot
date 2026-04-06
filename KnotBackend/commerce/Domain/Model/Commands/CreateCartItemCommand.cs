using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record CreateCartItemCommand(
        [Required] int ProductId,
        [Required] [Range(1, int.MaxValue)] int Quantity,
        [Required] int UserCustomerId
    );
}