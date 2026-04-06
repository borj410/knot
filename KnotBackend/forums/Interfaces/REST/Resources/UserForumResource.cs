using System;
using System.ComponentModel.DataAnnotations;
using KnotBackend.shared.Resources;
using KnotBackend.shared.Validation;

namespace KnotBackend.forums.Interfaces.REST.Resources
{
    public record UserForumResource(
        int UserCustomerId,
        
        int ForumId,
        
        [DataType(DataType.DateTime)]
        [DateRangeToday(MinimumDate = "1900-01-01", ErrorResourceType = typeof(SharedResource), ErrorResourceName = "DateNotInRange")]
        DateTime JoinedDate
    );
}