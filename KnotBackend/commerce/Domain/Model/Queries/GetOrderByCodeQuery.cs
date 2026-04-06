using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetOrderByCodeQuery(
        [Required] [StringLength(6)] string OrderCode
    );
}