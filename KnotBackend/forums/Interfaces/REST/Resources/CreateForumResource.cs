using System.ComponentModel.DataAnnotations;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record CreateForumResource(
        [Required(ErrorMessage = "EmptyField")]
        [StringLength(100, ErrorMessage = "MaxLengthError")]
        string Name,
        
        [Required(ErrorMessage = "EmptyField")]
        [StringLength(500, ErrorMessage = "MaxLengthError")]
        string Description,
        
        [Required(ErrorMessage = "EmptyField")]
        ForumType Type, 
        
        string? Image, 
        
        string? Banner 
    );
}