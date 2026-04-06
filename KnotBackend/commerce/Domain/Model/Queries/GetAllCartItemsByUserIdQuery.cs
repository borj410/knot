using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetAllCartItemsByUserIdQuery(
        [Required] int UserCustomerId
    );
}