using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetCartItemByIdQuery(
        [Required] int CartItemId
    );
}