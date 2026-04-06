using System.ComponentModel.DataAnnotations;
using KnotBackend.users.Application.Resources;

namespace KnotBackend.users.Interfaces.REST.Resources
{
    public record class UpdateUserResource
    {
      
        [StringLength(100, MinimumLength = 3, ErrorMessage = "LengthError")]
        public string? Display { get; init; }
        [StringLength(100, ErrorMessage = "MaxLengthError")]
        [EmailAddress(ErrorMessageResourceType = typeof(DataAnnotations), ErrorMessageResourceName = "EmailError")]
        public string? Email { get; init; }
        public string? Icon { get; init; } 
        [StringLength(255, ErrorMessage = "MaxLengthError")]
        public string? Phrase { get; init; } 

        
        public UpdateUserResource(string? display, string? email, string? icon, string? phrase)
        {
            Display = display;
            Email = email;
            Icon = icon;
            Phrase = phrase;
        }

        
        public UpdateUserResource() { }
    }
}