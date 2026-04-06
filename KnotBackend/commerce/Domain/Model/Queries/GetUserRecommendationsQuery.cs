using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.Queries
{
    public record GetUserRecommendationsQuery(
        [Required] int UserCustomerId
    );
}