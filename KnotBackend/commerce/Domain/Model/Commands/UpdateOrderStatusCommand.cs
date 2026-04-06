using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record UpdateOrderStatusCommand(
        [Required] int OrderId,
        [Required] string Status
    );
}