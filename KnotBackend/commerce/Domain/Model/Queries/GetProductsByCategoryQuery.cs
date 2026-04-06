using KnotBackend.commerce.Domain.Model.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetProductsByCategoryQuery(
        [Required] Category Category
    );
}
