using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetOrdersByUserIdQuery(
        [Required] int UserCustomerId
    );
}