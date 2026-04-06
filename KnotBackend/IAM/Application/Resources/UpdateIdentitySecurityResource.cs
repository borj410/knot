using System.ComponentModel.DataAnnotations;

namespace KnotBackend.IAM.Interfaces.REST.Resources
{
    public record UpdateIdentitySecurityResource(
        [Required]
        string CurrentPassword,
        
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Username must be between 6 and 20 characters.")]
        string? NewUsername, 

        [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 20 characters.")]
        string? NewPassword
    );
}