using System.ComponentModel.DataAnnotations;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record CreatePostResource(
        [Required(ErrorMessage = "EmptyField")]
        [StringLength(500, ErrorMessage = "MaxLengthError")]
        string Content,
        
        string Img
    );
}