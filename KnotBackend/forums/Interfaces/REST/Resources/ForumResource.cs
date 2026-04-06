using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record ForumResource(
        int Id,
        
        [StringLength(100, ErrorMessage = "MaxLengthError")]
        string Name,
        
        [StringLength(500, ErrorMessage = "MaxLengthError")]
        string Description,
        
        ForumType Type,
        
        int OwnerId,
        
        string Image,
        
        string Banner
    );
}