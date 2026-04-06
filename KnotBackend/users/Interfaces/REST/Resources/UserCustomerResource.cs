using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using KnotBackend.users.Application.Resources;
// using KnotBackend.commerce.Interfaces.REST.Resources;

namespace KnotBackend.users.Interfaces.REST.Resources
{
    
    public record UserCustomerResource(
        int Id,
        
        [StringLength(100, MinimumLength = 3, ErrorMessage = "LengthError")]
        string Display,
        
        [StringLength(50, MinimumLength = 3, ErrorMessage = "LengthError")]
        string Username,
        
        [StringLength(100, ErrorMessage = "MaxLengthError")]
        [EmailAddress(ErrorMessageResourceType = typeof(DataAnnotations), ErrorMessageResourceName = "EmailError")]
        string Email,
        
        string Icon,
        
        string Phrase,
        
        string Subscription,

        decimal Capital
        
    ) : UserResource(Id, Display, Username, Email); 
}