using System.ComponentModel.DataAnnotations; 

namespace KnotBackend.users.Interfaces.REST.Resources
{
    
    public record class UpdateUserCustomerResource : UpdateUserResource
    {
        public string? Icon { get; init; }
        
        [StringLength(255, ErrorMessage = "MaxLengthError")]
        public string? Phrase { get; init; }
        

        
        public UpdateUserCustomerResource(
            string? display,
            string? email,
            string? icon,
            string? phrase
        ) : base(display, email, icon, phrase)
        {
            Icon = icon;
            Phrase = phrase;
        }
        
        
        public UpdateUserCustomerResource() : base() { }
    }
}