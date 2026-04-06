using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetProductsBySellerIdQuery(
        [Required] int SellerId
    );
}