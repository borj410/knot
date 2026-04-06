using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetOrderByIdQuery(
        [Required] int OrderId
    );
}