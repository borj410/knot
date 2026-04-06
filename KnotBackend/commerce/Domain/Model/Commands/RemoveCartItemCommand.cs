using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record RemoveCartItemCommand(
        [Required] int CartItemId,
        [Required] int UserCustomerId
    );
}