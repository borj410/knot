using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record UpdateReviewResource(
        [Required] string Content,
        [Required] [Range(1, 5)] int Stars
    );
}
