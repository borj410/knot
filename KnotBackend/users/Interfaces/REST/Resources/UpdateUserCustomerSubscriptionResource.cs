using System.ComponentModel.DataAnnotations;

namespace KnotBackend.users.Interfaces.REST.Resources
{
    public record UpdateUserCustomerSubscriptionResource(
        [Required(ErrorMessage = "EmptyField")]
        [StringLength(50, ErrorMessage = "MaxLengthError")] 
        string NewSubscriptionPlan
    );
}