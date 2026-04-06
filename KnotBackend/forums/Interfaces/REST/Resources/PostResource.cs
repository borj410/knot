using System;
using System.ComponentModel.DataAnnotations;
using KnotBackend.shared.Resources;
using KnotBackend.shared.Validation;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record PostResource(
        int Id,
        
        int ForumId,
        
        int UserId,
        
        [StringLength(255, ErrorMessage = "MaxLengthError")]
        string Username,
        
        [StringLength(500, ErrorMessage = "MaxLengthError")]
        string Content,
        
        string Img,
        
        [DataType(DataType.DateTime)]
        [DateRangeToday(MinimumDate = "1900-01-01", ErrorResourceType = typeof(SharedResource), ErrorResourceName = "DateNotInRange")]
        DateTime CreatedAt 
    );
}